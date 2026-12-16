import { useState } from 'react';

/** useState zapamiętany w localStorage (np. „ID właściciela (dev)”). Działa też, gdy localStorage jest zablokowany. */
export function useStoredState(key: string, initial = ''): [string, (value: string) => void] {
  const [value, setValue] = useState<string>(() => {
    try {
      return localStorage.getItem(key) ?? initial;
    } catch {
      return initial;
    }
  });

  const save = (next: string) => {
    setValue(next);
    try {
      localStorage.setItem(key, next);
    } catch {
      // brak dostępu do localStorage (np. tryb prywatny) – wartość zostaje tylko w pamięci
    }
  };

  return [value, save];
}
