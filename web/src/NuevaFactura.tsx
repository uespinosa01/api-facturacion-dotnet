import { useEffect, useMemo, useState } from 'react'
import { api } from './api'
import { dinero, redondear, tasaFactor } from './formato'
import type { Cliente, Producto } from './tipos'

interface Renglon {
  clave: number
  productoId: number | ''
  cantidad: number
}

let siguienteClave = 1
const renglonVacio = (): Renglon => ({ clave: siguienteClave++, productoId: '', cantidad: 1 })

export function NuevaFactura({ onCreada }: { onCreada: (id: number) => void }) {
  const [clientes, setClientes] = useState<Cliente[]>([])
  const [productos, setProductos] = useState<Producto[]>([])
  const [clienteId, setClienteId] = useState<number | ''>('')
  const [fechaFactura, setFechaFactura] = useState(() => new Date().toISOString().slice(0, 10))
  const [renglones, setRenglones] = useState<Renglon[]>([renglonVacio()])
  const [error, setError] = useState<string | null>(null)
  const [guardando, setGuardando] = useState(false)

  useEffect(() => {
    Promise.all([api.clientes(), api.productos()])
      .then(([c, p]) => (setClientes(c), setProductos(p)))
      .catch((e: Error) => setError(e.message))
  }, [])

  // Vista previa con la misma regla que el servidor (IVA redondeado por partida).
  // El total definitivo siempre lo calcula la API.
  const previa = useMemo(() => {
    let subtotal = 0
    let iva = 0
    for (const r of renglones) {
      const producto = productos.find((p) => p.id === r.productoId)
      if (!producto || r.cantidad <= 0) continue
      const importe = redondear(producto.precioUnitario * r.cantidad)
      subtotal += importe
      iva += redondear(importe * tasaFactor[producto.tasaIva])
    }
    return { subtotal: redondear(subtotal), iva: redondear(iva), total: redondear(subtotal + iva) }
  }, [renglones, productos])

  const cambiar = (clave: number, cambios: Partial<Renglon>) =>
    setRenglones((rs) => rs.map((r) => (r.clave === clave ? { ...r, ...cambios } : r)))

  const validos = renglones.filter((r) => r.productoId !== '' && r.cantidad > 0)

  async function guardar(e: React.FormEvent) {
    e.preventDefault()
    setGuardando(true)
    try {
      const factura = await api.crearFactura({
        clienteId: Number(clienteId),
        fecha: fechaFactura,
        partidas: validos.map((r) => ({ productoId: Number(r.productoId), cantidad: r.cantidad })),
      })
      onCreada(factura.id)
    } catch (err) {
      setError((err as Error).message)
    } finally {
      setGuardando(false)
    }
  }

  return (
    <form className="panel" onSubmit={guardar}>
      <div className="panel-encabezado">
        <h2>Nueva factura</h2>
      </div>

      <div className="campos">
        <label>
          Cliente
          <select value={clienteId} onChange={(e) => setClienteId(e.target.value ? Number(e.target.value) : '')} required>
            <option value="">Selecciona un cliente</option>
            {clientes.map((c) => (
              <option key={c.id} value={c.id}>
                {c.razonSocial} ({c.rfc})
              </option>
            ))}
          </select>
        </label>
        <label>
          Fecha
          <input type="date" value={fechaFactura} onChange={(e) => setFechaFactura(e.target.value)} required />
        </label>
      </div>

      <h3>Partidas</h3>
      {renglones.map((r) => (
        <div className="renglon" key={r.clave}>
          <select
            aria-label="Producto"
            value={r.productoId}
            onChange={(e) => cambiar(r.clave, { productoId: e.target.value ? Number(e.target.value) : '' })}
          >
            <option value="">Producto…</option>
            {productos.map((p) => (
              <option key={p.id} value={p.id}>
                {p.descripcion} · {dinero(p.precioUnitario)}
              </option>
            ))}
          </select>
          <input
            aria-label="Cantidad"
            type="number"
            min="0.0001"
            step="any"
            value={r.cantidad}
            onChange={(e) => cambiar(r.clave, { cantidad: Number(e.target.value) })}
          />
          <button
            type="button"
            aria-label="Quitar partida"
            disabled={renglones.length === 1}
            onClick={() => setRenglones((rs) => rs.filter((x) => x.clave !== r.clave))}
          >
            ✕
          </button>
        </div>
      ))}
      <button type="button" onClick={() => setRenglones((rs) => [...rs, renglonVacio()])}>
        + Agregar partida
      </button>

      <dl className="totales">
        <dt>Subtotal</dt>
        <dd>{dinero(previa.subtotal)}</dd>
        <dt>IVA</dt>
        <dd>{dinero(previa.iva)}</dd>
        <dt>Total estimado</dt>
        <dd className="total">{dinero(previa.total)}</dd>
      </dl>

      {error && <p className="error">{error}</p>}

      <div className="acciones">
        <button type="submit" className="primario" disabled={guardando || !clienteId || validos.length === 0}>
          Guardar borrador
        </button>
      </div>
    </form>
  )
}
