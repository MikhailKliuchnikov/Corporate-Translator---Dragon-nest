

export default function BusinessPlan() {
  return (
    <section className="page">
      <div className="page-intro">
        <p className="section-label">Strategy</p>
        <h2>Short about Strategy</h2>
      </div>

      <div className="stats-grid">
        <div className="card">
          <h4>MVP Timeline</h4>
          <p>12 Weeks.</p>
        </div>
        <div className="card">
          <h4>Total Budget (MVP)</h4>
          <p>1,500,000 SEK.</p>
        </div>
        <div className="card">
          <h4>Year 1 Goal</h4>
          <p>20 Active B2B Clients.</p>
          <p>5 Large Enterprises.</p>
        </div>
      </div>

      <h2>Intäktsmodell</h2>
      <p>Det fina med mjukvara är att när du väl har byggt din MVP för 1,5 miljoner, kostar det nästan ingenting extra att ha 10 000 användare istället för 500 (förutom lite högre APIs-kostnader till AI-leverantören).</p>
      <p>Projektet bygger på en prenumerationsbaserad affärsmodell (SaaS) med månatliga och/eller årliga avtal. Intäkterna är direkt kopplade till projektmålen gällande antalet prenumererande företag (projekterad tillväxt från 100 till 3000 företag under en 7-årsperiod). 
<br /><strong>En gratisversion av modellen finns också tillgänglig för alla att testa.</strong></p>


      <div className="section-block">
        <h3>SWOT Highlights</h3>
        <div className="split-grid">

          <div className="card strengths">
            <h4>Strengths</h4>
            <ul>
              <li>Clear core idea addressing a real problem.</li>
              <li>Scalable SaaS subscription model.</li>
              <li>Integration possibilities - APIs, Zoom, Slack, Teams etc.</li>
              <li>First-mover advantage in a niche market.</li>
              <li>Strong worth ground - Clear position based on transparency.</li>
            </ul>
          </div>

          <div className="card weaknesses">
            <h4>Weaknesses</h4>
            <ul>
              <li>Pioneer in the niche fee</li>
              <li>Dependence on external AI technology.</li>
              <li>Value of transparency can be hard to quantify financially.</li>
              <li>Potential resistance from traditional corporate culture.</li>
              <li>Data protection and Jurisdictional risks.</li>
            </ul>
          </div>

          <div className="card opportunities">
            <h4>Opportunities</h4>
            <ul>
              <li>Expansion into new markets. International expansion.</li>
              <li>Partnerships with other tech companies.</li>
              <li>Quick technical development in AI</li>
              <li>Increasing demand for transparency in business.</li>
            </ul>
          </div>

          <div className="card threats">
            <h4>Threats</h4>
            <ul>
              <li>Big companies (Microsoft, Google etc) can implement similar functions directly in their platforms.</li>
              <li>Reputation risks: the instrument can be seen as satirical and can drive people towards a conflict.</li>
              <li>Potential resistance from traditional corporate culture.</li>
              <li>Data protection and Jurisdictional risks.</li>
            </ul>
          </div>

        </div>
      </div>
    </section>
  )
}
