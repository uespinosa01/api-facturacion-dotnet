import { useEffect, useState } from 'react'
import { api } from './api'
import { Estado } from './Estado'
import { dinero, fecha, folio, tasaTexto } from './formato'
import type { Factura } from './tipos'

interface Props {
  id: number
  onCambio: () => void
}

export function FacturaDetalle({ id, onCambio }: Props) {
  const [factura, setFactura] = useState<Factura | null>(null)
  const [error, setError] = useState<string | null>(null)
  const [motivo, setMotivo] = useState('')
  const [cancelando, setCancelando] = useState(false)
  const [ocupado, setOcupado] = useState(false)

  useEffect(() => {
    let vigente = true
    api
      .factura(id)
      .then((f) => vigente && (setFactura(f), setError(null)))
      .catch((e: Error) => vigente && setError(e.message))
    return () => {
      vigente = false
    }
  }, [id])

  async function ejecutar(accion: () => Promise<Factura>) {
    setOcupado(true)
    try {
      setFactura(await accion())
      setError(null)
      setCancelando(false)
      onCambio()
    } catch (e) {
      setError((e as Error).message)
    } finally {
      setOcupado(false)
    }
  }

  if (!factura) return <section className="panel">{error ? <p className="error">{error}</p> : 'Cargando…'}</section>

  return (
    <section className="panel">
      <div className="panel-encabezado">
        <h2>Factura {folio(factura.serie, factura.folio)}</h2>
        <Estado estado={factura.estado} />
      </div>
      <p className="meta">
        Fecha {fecha(factura.fecha)}
        {factura.motivoCancelacion && <> · Cancelada: {factura.motivoCancelacion}</>}
      </p>

      <div className="tabla-contenedor">
        <table>
          <thead>
            <tr>
              <th>Concepto</th>
              <th className="num">Cant.</th>
              <th className="num">Precio</th>
              <th className="num">IVA</th>
              <th className="num">Importe</th>
            </tr>
          </thead>
          <tbody>
            {factura.partidas.map((p) => (
              <tr key={p.id}>
                <td className="concepto">{p.descripcion}</td>
                <td className="num">{p.cantidad}</td>
                <td className="num">{dinero(p.precioUnitario)}</td>
                <td className="num">{tasaTexto[p.tasaIva]}</td>
                <td className="num">{dinero(p.importe)}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      <dl className="totales">
        <dt>Subtotal</dt>
        <dd>{dinero(factura.subtotal)}</dd>
        <dt>IVA</dt>
        <dd>{dinero(factura.iva)}</dd>
        <dt>Total</dt>
        <dd className="total">{dinero(factura.total)}</dd>
      </dl>

      {error && <p className="error">{error}</p>}

      <div className="acciones">
        {factura.estado === 'Borrador' && (
          <button className="primario" disabled={ocupado} onClick={() => ejecutar(() => api.emitir(factura.id))}>
            Emitir factura
          </button>
        )}
        {factura.estado === 'Emitida' && !cancelando && (
          <button className="peligro" onClick={() => setCancelando(true)}>
            Cancelar factura
          </button>
        )}
      </div>

      {cancelando && (
        <form
          className="cancelar"
          onSubmit={(e) => {
            e.preventDefault()
            ejecutar(() => api.cancelar(factura.id, motivo))
          }}
        >
          <label>
            Motivo de cancelación
            <input value={motivo} onChange={(e) => setMotivo(e.target.value)} autoFocus maxLength={500} />
          </label>
          <div className="acciones">
            <button type="button" onClick={() => setCancelando(false)}>
              Volver
            </button>
            <button type="submit" className="peligro" disabled={ocupado || !motivo.trim()}>
              Confirmar cancelación
            </button>
          </div>
        </form>
      )}
    </section>
  )
}
