import { FilledButton, TSBCard } from '@tsb/common-components'
import './App.css'

function App() {
  return (
    <main className="app-shell">
      <header className="page-header">
        <p className="eyebrow">Transportation Safety Board of Canada</p>
        <h1>RODS</h1>
        <p className="subtitle">Rail Occurrence Data System</p>
      </header>

      <section className="content" aria-labelledby="welcome-heading">
        <TSBCard title="Application foundation">
          <div className="card-content">
            <div>
              <h2 id="welcome-heading">RODS React is ready</h2>
              <p>
                The application is configured with React, TypeScript, Vite,
                Fluent UI, and the TSB React Common Component Library.
              </p>
            </div>
            <FilledButton text="TSB components connected" disabled icon={null} />
          </div>
        </TSBCard>
      </section>
    </main>
  )
}

export default App
