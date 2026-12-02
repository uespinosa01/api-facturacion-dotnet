export type EstadoFactura = 'Borrador' | 'Emitida' | 'Cancelada'
export type TasaIva = 'Exento' | 'Frontera8' | 'General16'

export interface Cliente {
  id: number
  rfc: string
  razonSocial: string
}

export interface Producto {
  id: number
  clave: string
  descripcion: string
  precioUnitario: number
  tasaIva: TasaIva
}

export interface Partida {
  id: number
  productoId: number
  descripcion: string
  cantidad: number
  precioUnitario: number
  tasaIva: TasaIva
  importe: number
  iva: number
}

export interface Factura {
  id: number
  clienteId: number
  fecha: string
  estado: EstadoFactura
  serie: string | null
  folio: number | null
  subtotal: number
  iva: number
  total: number
  fechaEmision: string | null
  fechaCancelacion: string | null
  motivoCancelacion: string | null
  partidas: Partida[]
}

export interface FacturaResumen {
  id: number
  clienteId: number
  cliente: string
  fecha: string
  estado: EstadoFactura
  serie: string | null
  folio: number | null
  total: number
}

export interface Pagina<T> {
  elementos: T[]
  numeroPagina: number
  tamanoPagina: number
  total: number
}
