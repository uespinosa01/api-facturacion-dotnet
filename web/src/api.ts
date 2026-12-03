import type { Cliente, Factura, FacturaResumen, Pagina, Producto } from './tipos'

/** Error con el mensaje que devuelve la API en formato ProblemDetails. */
export class ErrorApi extends Error {}

async function pedir<T>(ruta: string, opciones?: RequestInit): Promise<T> {
  const respuesta = await fetch(ruta, {
    ...opciones,
    headers: { 'Content-Type': 'application/json', ...opciones?.headers },
  })
  if (!respuesta.ok) {
    const problema = await respuesta.json().catch(() => null)
    const detalle =
      problema?.detail ??
      (problema?.errors ? Object.values(problema.errors).flat().join(' ') : null) ??
      `Error ${respuesta.status}`
    throw new ErrorApi(detalle)
  }
  return respuesta.status === 204 ? (undefined as T) : respuesta.json()
}

export const api = {
  clientes: () => pedir<Cliente[]>('/api/clientes'),
  productos: () => pedir<Producto[]>('/api/productos'),

  facturas: (filtros: { estado?: string; pagina: number }) => {
    const q = new URLSearchParams({ pagina: String(filtros.pagina), tamanoPagina: '10' })
    if (filtros.estado) q.set('estado', filtros.estado)
    return pedir<Pagina<FacturaResumen>>(`/api/facturas?${q}`)
  },
  factura: (id: number) => pedir<Factura>(`/api/facturas/${id}`),

  crearFactura: (datos: { clienteId: number; fecha: string; partidas: { productoId: number; cantidad: number }[] }) =>
    pedir<Factura>('/api/facturas', { method: 'POST', body: JSON.stringify(datos) }),
  emitir: (id: number) => pedir<Factura>(`/api/facturas/${id}/emitir`, { method: 'POST', body: '{}' }),
  cancelar: (id: number, motivo: string) =>
    pedir<Factura>(`/api/facturas/${id}/cancelar`, { method: 'POST', body: JSON.stringify({ motivo }) }),
}
