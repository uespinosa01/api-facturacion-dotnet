import { useEffect, useState } from 'react'
import { api } from './api'
import { Estado } from './Estado'
import { dinero, fecha, folio } from './formato'
import type { FacturaResumen, Pagina } from './tipos'

interface Props {
  seleccionada: number | null
  onSeleccionar: (id: number) => void
  version: number
}

export function FacturasLista({ seleccionada, onSeleccionar, version }: Props) {
  const [estado, setEstado] = useState('')
  const [pagina, setPagina] = useState(1)
  const [datos, setDatos] = useState<Pagina<FacturaResumen> | null>(null)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    let vigente = true
    api
      .facturas({ estado, pagina })
      .then((d) => vigente && (setDatos(d), setError(null)))
      .catch((e: Error) => vigente && setError(e.message))
    return () => {
      vigente = false
    }
  }, [estado, pagina, version])

  const paginas = datos ? Math.max(1, Math.ceil(datos.total / datos.tamanoPagina)) : 1

  return (
    <section className="panel">
      <div className="panel-encabezado">
        <h2>Facturas</h2>
        <label>
          Estado{' '}
          <select
            value={estado}
            onChange={(e) => {
              setEstado(e.target.value)
              setPagina(1)
            }}
          >
            <option value="">Todos</option>
            <option>Borrador</option>
            <option>Emitida</option>
            <option>Cancelada</option>
          </select>
        </label>
      </div>

      {error && <p className="error">{error}</p>}

      <div className="tabla-contenedor">
        <table>
          <thead>
            <tr>
              <th>Folio</th>
              <th>Cliente</th>
              <th>Fecha</th>
              <th>Estado</th>
              <th className="num">Total</th>
            </tr>
          </thead>
          <tbody>
            {datos?.elementos.map((f) => (
              <tr
                key={f.id}
                className={f.id === seleccionada ? 'activa' : undefined}
                onClick={() => onSeleccionar(f.id)}
                tabIndex={0}
                onKeyDown={(e) => e.key === 'Enter' && onSeleccionar(f.id)}
              >
                <td>{folio(f.serie, f.folio)}</td>
                <td>{f.cliente}</td>
                <td>{fecha(f.fecha)}</td>
                <td>
                  <Estado estado={f.estado} />
                </td>
                <td className="num">{dinero(f.total)}</td>
              </tr>
            ))}
            {datos?.elementos.length === 0 && (
              <tr>
                <td colSpan={5} className="vacio">
                  No hay facturas con ese filtro.
                </td>
              </tr>
            )}
          </tbody>
        </table>
      </div>

      <div className="paginacion">
        <button disabled={pagina <= 1} onClick={() => setPagina(pagina - 1)}>
          Anterior
        </button>
        <span>
          Página {pagina} de {paginas} · {datos?.total ?? 0} facturas
        </span>
        <button disabled={pagina >= paginas} onClick={() => setPagina(pagina + 1)}>
          Siguiente
        </button>
      </div>
    </section>
  )
}
