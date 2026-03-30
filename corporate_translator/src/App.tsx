import { useState } from 'react';
import BusinessPlan from './components/BuisnessPlan'
import ProjectIdea from './components/ProjectDescription'
import SomethingElse from './components/SomethingElse'

function App() {
  const [currentView, setCurrentView] = useState('plan');

  const renderMainContent = () => {
    switch(currentView) {
      case 'plan': return <BusinessPlan />;
      case 'idea': return <ProjectIdea />;
      case 'somethingElse': return <SomethingElse />;
      default: return <BusinessPlan />;
    }
  };

  return (
    <div className="app-container">
      <header>
        <nav>
          <button onClick={() => setCurrentView('plan')}>Affärsplan</button>
          <button onClick={() => setCurrentView('idea')}>Projektidé</button>
          <button onClick={() => setCurrentView('somethingElse')}>Something else</button>
        </nav>
      </header>

      <main>
        {renderMainContent()}
      </main>

      <footer>
        <p>© 2026 Corporate Translator</p>
      </footer>
    </div>
  );
}

export default App;