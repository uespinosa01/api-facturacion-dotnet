import { useState } from 'react'
import { FacturaDetalle } from './FacturaDetalle'
import { FacturasLista } from './FacturasLista'
import { NuevaFactura } from './NuevaFactura'

type Vista = 'facturas' | 'nueva'

export default function App() {
  const [vista, setVista] = useState<Vista>('facturas')
  const [seleccionada, setSeleccionada] = useState<number | null>(null)
  const [version, setVersion] = useState(0)

  return (
    <>
      <header className="barra">
        <h1>Facturación</h1>
        <nav>
          <button className={vista === 'facturas' ? 'activo' : undefined} onClick={() => setVista('facturas')}>
            Facturas
          </button>
          <button className={vista === 'nueva' ? 'activo' : undefined} onClick={() => setVista('nueva')}>
            Nueva factura
          </button>
        </nav>
      </header>

      <main>
        {vista === 'facturas' ? (
          <div className="dos-columnas">
            <FacturasLista seleccionada={seleccionada} onSeleccionar={setSeleccionada} version={version} />
            {seleccionada ? (
              <FacturaDetalle key={seleccionada} id={seleccionada} onCambio={() => setVersion((v) => v + 1)} />
            ) : (
              <section className="panel vacio">Selecciona una factura para ver su detalle.</section>
            )}
          </div>
        ) : (
          <NuevaFactura
            onCreada={(id) => {
              setSeleccionada(id)
              setVersion((v) => v + 1)
              setVista('facturas')
            }}
          />
        )}
      </main>
    </>
  )
}
