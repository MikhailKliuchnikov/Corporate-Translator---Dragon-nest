import { NavLink, Route, Routes } from 'react-router-dom'
import BusinessPlan from './components/Pages/BuisnessPlan'
import ProjectIdea from './components/Pages/ProjectDescription'
import TranslatorExample from './components/Pages/TranslatorExample'
import './App.css'

function App() {
  return (
    <div className="site-shell">
      <header className="site-header">
        <div className="site-header-inner">
          <div>
            <p className="site-kicker">Corporate Translator</p>
            <h1 className="site-title">Corporate language, made clear.</h1>
          </div>

          <nav className="site-nav">
          <NavLink to="/buisness-plan" end>
            Affärsplan
          </NavLink>
          <NavLink to="/idea">Projektidé</NavLink>
          <NavLink to="/translator-example">
            Translator Example
          </NavLink>
          </nav>
        </div>
      </header>

      <main className="site-main">
        <Routes>
          <Route path="/buisness-plan" element={<BusinessPlan />} />
          <Route path="/idea" element={<ProjectIdea />} />
          <Route path="/translator-example" element={<TranslatorExample />} />
        </Routes>
      </main>

      <footer className="site-footer">
        <p>© 2026 Corporate Translator</p>
      </footer>
    </div>
  )
}

export default App
