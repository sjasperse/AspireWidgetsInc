import { useState } from 'react'
import { trace } from '@opentelemetry/api';
import reactLogo from './assets/react.svg'
import viteLogo from '/vite.svg'
import './App.css'

const appTracer = trace.getTracer('widgetsinc.website');

import FrontendTracer from './utils/FrontendTracer';
if (typeof window !== 'undefined') FrontendTracer();

function App() {
  const [submitted, setSubmitted] = useState(false);

  const handleSubmitOrder = async () => {
    await appTracer.startActiveSpan('orders.submit', async span => {
      setSubmitted(true);

      try {
        await fetch(`/api/orders/`, {
          method: 'POST',
          headers: {
            'content-type': 'application/json'
          },
          body: JSON.stringify({
            customerId: 'dummy',
            items: [
              { productId: "1", quantity: 1 },
              { productId: "2", quantity: 1 }
            ]
          })
        })
      } finally {
        span.end();
      }
    });

  }

  return (
    <>
      <div>
        <a href="https://vite.dev" target="_blank">
          <img src={viteLogo} className="logo" alt="Vite logo" />
        </a>
        <a href="https://react.dev" target="_blank">
          <img src={reactLogo} className="logo react" alt="React logo" />
        </a>
      </div>
      <h1>Vite + React</h1>
      <div className="card">
        <button disabled={submitted} onClick={handleSubmitOrder}>
          Submit Order
        </button>
        <p>
          Edit <code>src/App.tsx</code> and save to test HMR
        </p>
      </div>
      <p className="read-the-docs">
        Click on the Vite and React logos to learn more
      </p>
    </>
  )
}

export default App
