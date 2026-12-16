import { useEffect, useRef, useState } from 'react';
import { Map as MapLibreMap, Marker, NavigationControl } from 'maplibre-gl';
import 'maplibre-gl/dist/maplibre-gl.css';
import type { SpotOffer } from './types';

/** Styl OpenFreeMap (bez klucza API). Jedna stała – łatwo podmienić, gdyby serwer był niedostępny. */
const MAP_STYLE_URL = 'https://tiles.openfreemap.org/styles/liberty';

interface SpotsMapProps {
  center: { lat: number; lng: number };
  spots: SpotOffer[];
  selectedId: string | null;
  onSelect: (spotId: string) => void;
}

/** Czy przeglądarka obsługuje WebGL (MapLibre bez niego nie działa). */
function supportsWebGL(): boolean {
  try {
    const canvas = document.createElement('canvas');
    return !!(canvas.getContext('webgl2') ?? canvas.getContext('webgl'));
  } catch {
    return false;
  }
}

/** Mapa MapLibre z markerem celu i markerami wyników. Kilka miejsc na jednym parkingu = jeden marker. */
export default function SpotsMap({ center, spots, selectedId, onSelect }: SpotsMapProps) {
  const containerRef = useRef<HTMLDivElement>(null);
  const mapRef = useRef<MapLibreMap | null>(null);
  const initialCenter = useRef(center);
  const [mapError, setMapError] = useState(() => !supportsWebGL());

  // utworzenie mapy (raz); zmianę środka obsługuje efekt niżej
  useEffect(() => {
    if (!containerRef.current || !supportsWebGL()) return;
    const { lat, lng } = initialCenter.current;
    const map = new MapLibreMap({
      container: containerRef.current,
      style: MAP_STYLE_URL,
      center: [lng, lat], // najpierw długość!
      zoom: 14,
    });
    map.addControl(new NavigationControl({ showCompass: false }), 'top-right');
    map.on('error', () => setMapError(true));
    mapRef.current = map;
    return () => {
      map.remove();
      mapRef.current = null;
    };
  }, []);

  // przesunięcie na nowy cel
  useEffect(() => {
    mapRef.current?.easeTo({ center: [center.lng, center.lat] });
  }, [center.lat, center.lng]);

  // markery
  useEffect(() => {
    const map = mapRef.current;
    if (!map) return;
    const markers: Marker[] = [];

    const target = document.createElement('div');
    target.className = 'map-target';
    target.title = 'Cel';
    markers.push(new Marker({ element: target }).setLngLat([center.lng, center.lat]).addTo(map));

    const byParking = new Map<string, SpotOffer[]>();
    for (const s of spots) byParking.set(s.parkingId, [...(byParking.get(s.parkingId) ?? []), s]);

    for (const group of byParking.values()) {
      const first = group[0];
      const cheapest = Math.min(...group.map((s) => s.totalPrice));
      const el = document.createElement('button');
      el.type = 'button';
      el.className = `map-pin ${group.some((s) => s.spotId === selectedId) ? 'map-pin-active' : ''}`;
      el.textContent = `${cheapest.toFixed(0)} zł`;
      el.title = `${first.parkingName} (${group.length} wolne)`;
      el.addEventListener('click', () => onSelect(first.spotId));
      markers.push(new Marker({ element: el }).setLngLat([first.lng, first.lat]).addTo(map));
    }

    return () => markers.forEach((m) => m.remove());
  }, [spots, selectedId, onSelect, center.lat, center.lng]);

  return (
    <div className="spots-map">
      <div ref={containerRef} className="spots-map-canvas" />
      {mapError && (
        <div className="spots-map-error">Nie udało się wczytać mapy (OpenFreeMap). Lista wyników działa bez mapy.</div>
      )}
    </div>
  );
}
