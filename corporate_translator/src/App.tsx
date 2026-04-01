import { NavLink, Route, Routes } from 'react-router-dom'
import BusinessPlan from './components/Pages/BuisnessPlan'
import ProjectIdea from './components/Pages/ProjectDescription'
import TranslatorExample from './components/Pages/TranslatorExample'
import './App.css'

function App() {
  return (
    <div>
      <header>
        <nav>
          <NavLink to="/buisness-plan" end>
            Affärsplan
          </NavLink>
          <NavLink to="/idea">Projektidé</NavLink>
          <NavLink to="/translator-example">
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
