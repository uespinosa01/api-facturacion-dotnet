import type { EstadoFactura } from './tipos'

export function Estado({ estado }: { estado: EstadoFactura }) {
  return <span className={`estado estado-${estado.toLowerCase()}`}>{estado}</span>
}
