window.weatherMap = (function () {
    const instances = new Map();

    function escapeHtml(value) {
        if (value == null) return "";
        return String(value)
            .replace(/&/g, "&amp;")
            .replace(/</g, "&lt;")
            .replace(/>/g, "&gt;")
            .replace(/"/g, "&quot;")
            .replace(/'/g, "&#39;");
    }

    function getTempColor(temp) {
        if (temp == null) return "#64748b";
        if (temp <= 0) return "#0284c7";
        if (temp <= 10) return "#0d9488";
        if (temp <= 18) return "#f59e0b";
        if (temp <= 26) return "#ea580c";
        return "#dc2626";
    }

    function getAqiColor(aqi) {
        if (aqi == null) return "#64748b";
        if (aqi <= 20) return "#10b981";
        if (aqi <= 40) return "#84cc16";
        if (aqi <= 60) return "#eab308";
        if (aqi <= 80) return "#f97316";
        return "#ef4444";
    }

    function getHailColor(riskLevel) {
        switch (riskLevel) {
            case "Visoko": return "#dc2626";
            case "Srednje": return "#9333ea";
            default: return "#6366f1";
        }
    }

    function createLocationPinIcon() {
        return L.divIcon({
            className: "wm-active-pin-wrapper",
            html: '<div class="wm-active-pin"><span class="wm-active-pin-pulse"></span><span class="wm-active-pin-core"></span></div>',
            iconSize: [28, 28],
            iconAnchor: [14, 14]
        });
    }

    function initMap(elementId, dotNetRef, lat, lon, zoom) {
        disposeMap(elementId);

        const container = document.getElementById(elementId);
        if (!container || typeof L === "undefined") {
            return false;
        }

        const map = L.map(elementId, {
            center: [lat, lon],
            zoom: zoom || 8,
            zoomControl: false,
            attributionControl: true
        });

        L.tileLayer("https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png", {
            attribution: "&copy; OpenStreetMap",
            maxZoom: 19
        }).addTo(map);

        const marker = L.marker([lat, lon], {
            icon: createLocationPinIcon(),
            zIndexOffset: 1000
        }).addTo(map);

        const overlays = {
            air: L.layerGroup(),
            temperature: L.layerGroup(),
            storms: L.layerGroup(),
            hail: L.layerGroup()
        };

        map.on("click", function (e) {
            if (dotNetRef) {
                dotNetRef.invokeMethodAsync("OnMapClicked", e.latlng.lat, e.latlng.lng);
            }
        });

        instances.set(elementId, { map, marker, overlays, dotNetRef });

        setTimeout(() => map.invalidateSize(), 150);
        return true;
    }

    function setMarker(elementId, lat, lon, popupHtml, recenter, zoom) {
        const inst = instances.get(elementId);
        if (!inst) return;

        inst.marker.setLatLng([lat, lon]);
        if (popupHtml) {
            inst.marker.bindPopup(popupHtml, { closeButton: true, offset: [0, -10] });
        }
        if (recenter) {
            if (zoom) {
                inst.map.setView([lat, lon], zoom, { animate: true });
            } else {
                inst.map.panTo([lat, lon], { animate: true });
            }
        }
    }

    function zoomIn(elementId) {
        const inst = instances.get(elementId);
        if (inst) inst.map.zoomIn();
    }

    function zoomOut(elementId) {
        const inst = instances.get(elementId);
        if (inst) inst.map.zoomOut();
    }

    function getCurrentLocation() {
        return new Promise((resolve) => {
            if (!navigator.geolocation) {
                resolve(null);
                return;
            }

            navigator.geolocation.getCurrentPosition(
                (pos) => resolve({
                    latitude: pos.coords.latitude,
                    longitude: pos.coords.longitude
                }),
                () => resolve(null),
                { enableHighAccuracy: false, timeout: 5000, maximumAge: 300000 }
            );
        });
    }

    async function setOverlay(elementId, overlayName, enabled, points) {
        const inst = instances.get(elementId);
        if (!inst || !inst.overlays[overlayName]) return;

        const layerGroup = inst.overlays[overlayName];
        layerGroup.clearLayers();

        if (!enabled) {
            if (inst.map.hasLayer(layerGroup)) {
                inst.map.removeLayer(layerGroup);
            }
            return;
        }

        if (overlayName === "storms") {
            await buildStormOverlay(layerGroup, points, inst.dotNetRef);
        } else if (overlayName === "temperature") {
            buildTemperatureOverlay(layerGroup, points || [], inst.dotNetRef);
        } else if (overlayName === "air") {
            buildAirQualityOverlay(layerGroup, points || [], inst.dotNetRef);
        } else if (overlayName === "hail") {
            buildHailOverlay(layerGroup, points || [], inst.dotNetRef);
        }

        if (!inst.map.hasLayer(layerGroup)) {
            layerGroup.addTo(inst.map);
        }
    }

    function buildTemperatureOverlay(layerGroup, points, dotNetRef) {
        points.forEach(pt => {
            const color = getTempColor(pt.value);
            L.circle([pt.lat, pt.lon], {
                radius: 20000,
                color: color,
                fillColor: color,
                fillOpacity: 0.22,
                weight: 1
            }).addTo(layerGroup);

            const icon = L.divIcon({
                className: "wm-station-pill-wrapper",
                html: `<div class="wm-station-pill"><span class="wm-pill-dot" style="background:${color}"></span><span>${escapeHtml(pt.name)}</span><strong>${escapeHtml(pt.label)}</strong></div>`,
                iconSize: [0, 0],
                iconAnchor: [0, 14]
            });

            const m = L.marker([pt.lat, pt.lon], { icon }).addTo(layerGroup);
            m.on("click", () => {
                if (dotNetRef) dotNetRef.invokeMethodAsync("OnStationSelected", pt.name, pt.lat, pt.lon);
            });
        });
    }

    function buildAirQualityOverlay(layerGroup, points, dotNetRef) {
        points.forEach(pt => {
            const color = getAqiColor(pt.value);
            const circle = L.circle([pt.lat, pt.lon], {
                radius: 22000,
                color: color,
                fillColor: color,
                fillOpacity: 0.28,
                weight: 1.5
            })
                .bindPopup(`<strong>${escapeHtml(pt.name)}</strong><br/>${escapeHtml(pt.details || ("EAQI: " + pt.label))}`)
                .addTo(layerGroup);

            circle.on("click", () => {
                if (dotNetRef) dotNetRef.invokeMethodAsync("OnStationSelected", pt.name, pt.lat, pt.lon);
            });
        });
    }

    async function buildStormOverlay(layerGroup, points, dotNetRef) {
        try {
            const resp = await fetch("https://api.rainviewer.com/public/weather-maps.json");
            if (resp.ok) {
                const data = await resp.json();
                const past = data?.radar?.past;
                if (Array.isArray(past) && past.length > 0 && data.host) {
                    const latest = past[past.length - 1];
                    L.tileLayer(`${data.host}${latest.path}/256/{z}/{x}/{y}/2/1_1.png`, {
                        opacity: 0.58,
                        maxNativeZoom: 7,
                        maxZoom: 19,
                        attribution: "Radar: RainViewer"
                    }).addTo(layerGroup);
                }
            }
        } catch {
            // Radarski vir trenutno ni dosegljiv
        }

        (points || []).forEach(pt => {
            const c = L.circle([pt.lat, pt.lon], {
                radius: 24000,
                color: "#ef4444",
                fillColor: "#f97316",
                fillOpacity: 0.25,
                dashArray: "6 4",
                weight: 1.8
            })
                .bindPopup(`<strong>${escapeHtml(pt.name)}</strong><br/>${escapeHtml(pt.details || pt.label)}`)
                .addTo(layerGroup);

            c.on("click", () => {
                if (dotNetRef) dotNetRef.invokeMethodAsync("OnStationSelected", pt.name, pt.lat, pt.lon);
            });
        });
    }

    function buildHailOverlay(layerGroup, points, dotNetRef) {
        points.forEach(pt => {
            const color = getHailColor(pt.label);
            const c = L.circle([pt.lat, pt.lon], {
                radius: 18000,
                color: color,
                fillColor: color,
                fillOpacity: 0.30,
                weight: 1.8,
                dashArray: "4 4"
            })
                .bindPopup(`<strong>${escapeHtml(pt.name)}</strong><br/>Tveganje toče: ${escapeHtml(pt.label)}<br/>${escapeHtml(pt.details || "")}`)
                .addTo(layerGroup);

            c.on("click", () => {
                if (dotNetRef) dotNetRef.invokeMethodAsync("OnStationSelected", pt.name, pt.lat, pt.lon);
            });
        });
    }

    function disposeMap(elementId) {
        const inst = instances.get(elementId);
        if (!inst) return;
        inst.map.remove();
        instances.delete(elementId);
    }

    return {
        initMap,
        setMarker,
        zoomIn,
        zoomOut,
        getCurrentLocation,
        setOverlay,
        disposeMap
    };
})();
