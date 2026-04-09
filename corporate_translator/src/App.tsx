import { NavLink, Route, Routes } from 'react-router-dom'
import Presentation from './components/Presentation/Presentation'
import BusinessPlan from './components/Presentation/Pages/BuisnessPlan'
import ProjectIdea from './components/Presentation/Pages/ProjectDescription'
import Website from './components/Website/Website'

import './App.css'
import TranslatorExample from './components/Presentation/Pages/TranslatorExample'

function App() {
  return (
    <div className="site-shell">
      <header className="site-header">
        <div className="site-header-inner">
          <div>
            <h1>Corporate Translator</h1>
          </div>

          <nav className="site-nav">
          <NavLink to="/presentation" end>
            Presentation
          </NavLink>
          <NavLink to="/website">Website</NavLink>
         
          </nav>
        </div>
      </header>

      <main className="site-main">
        <Routes>
          <Route path="/" element={<Presentation />} />

          <Route path="/presentation" element={<Presentation />}>
            <Route path="/presentation/buisness-plan" element={<BusinessPlan />} />
            <Route path="/presentation/idea" element={<ProjectIdea />} />
            <Route path="/presentation/translator-example" element={<TranslatorExample />} />
          </Route>

          <Route path="/website" element={<Website />} />
        </Routes>
      </main>

      <footer className="site-footer">
        <p>© 2026 Corporate Translator</p>
      </footer>
    </div>
  )
}

export default App
