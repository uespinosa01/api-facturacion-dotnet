import type { TasaIva } from './tipos'

const moneda = new Intl.NumberFormat('es-MX', { style: 'currency', currency: 'MXN' })

export const dinero = (valor: number) => moneda.format(valor)

export const fecha = (iso: string) =>
  new Date(`${iso}T00:00:00`).toLocaleDateString('es-MX', { day: '2-digit', month: 'short', year: 'numeric' })

export const folio = (serie: string | null, numero: number | null) => (numero ? `${serie}-${numero}` : '—')

export const tasaTexto: Record<TasaIva, string> = { General16: '16 %', Frontera8: '8 %', Exento: 'Exento' }

export const tasaFactor: Record<TasaIva, number> = { General16: 0.16, Frontera8: 0.08, Exento: 0 }

/** Mismo redondeo que el servidor: 2 decimales, mitad hacia arriba. */
export const redondear = (valor: number) => Math.round((valor + Number.EPSILON) * 100) / 100
