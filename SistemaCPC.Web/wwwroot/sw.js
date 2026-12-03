const CACHE = "sistema-cpc-v1";
const SIN_CONEXION = "/offline.html";
const PRECARGA = [SIN_CONEXION, "/img/logo-cpc.png", "/img/icono-192.png"];

self.addEventListener("install", evento => {
    evento.waitUntil(caches.open(CACHE).then(cache => cache.addAll(PRECARGA)).then(() => self.skipWaiting()));
});

self.addEventListener("activate", evento => {
    evento.waitUntil(caches.keys()
        .then(nombres => Promise.all(nombres.filter(nombre => nombre !== CACHE).map(nombre => caches.delete(nombre))))
        .then(() => self.clients.claim()));
});

self.addEventListener("fetch", evento => {
    const solicitud = evento.request;

    if (solicitud.method !== "GET") {
        return;
    }

    if (solicitud.mode === "navigate") {
        evento.respondWith(fetch(solicitud).catch(() => caches.match(SIN_CONEXION)));
        return;
    }

    const ruta = new URL(solicitud.url);

    if (ruta.origin === self.location.origin && PRECARGA.includes(ruta.pathname)) {
        evento.respondWith(fetch(solicitud).catch(() => caches.match(ruta.pathname)));
    }
});
