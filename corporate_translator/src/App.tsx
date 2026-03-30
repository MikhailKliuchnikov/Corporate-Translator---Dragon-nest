import { NavLink, Route, Routes } from 'react-router-dom'
import BusinessPlan from './components/Pages/BuisnessPlan'
import ProjectIdea from './components/Pages/ProjectDescription'
import TranslatorExample from './components/Pages/TranslatorExample'
import './App.css'

function App() {


  return (
    <div className="app-container">
      <header>
        <nav>
          <NavLink
            to="/buisness-plan"
            className={({ isActive }) => (isActive ? 'nav-button active' : 'nav-button')}
            end
          >
            Affärsplan
          </NavLink>
          <NavLink
            to="/idea"
            className={({ isActive }) => (isActive ? 'nav-button active' : 'nav-button')}
          >
            Projektidé
          </NavLink>
          <NavLink
            to="/translator-example"
            className={({ isActive }) => (isActive ? 'nav-button active' : 'nav-button')}
          >
            Translator Example
          </NavLink>
        </nav>
      </header>

      <main>
        <Routes>
          <Route path="/buisness-plan" element={<BusinessPlan />} />
          <Route path="/idea" element={<ProjectIdea />} />
          <Route path="/translator-example" element={<TranslatorExample />} />
        </Routes>
      </main>

      <footer>
        <p>© 2026 Corporate Translator</p>
      </footer>
    </div>
  )
}

export default App
