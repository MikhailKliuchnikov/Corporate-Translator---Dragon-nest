

export default function BusinessPlan() {
  return (
    <section className="page">
      <div className="page-intro">
        <p className="section-label">Strategy</p>
        <h2>Business Plan & Strategy</h2>
      </div>

      <div className="stats-grid">
        <div className="card">
          <h4>MVP Timeline</h4>
          <p>12 Weeks.</p>
        </div>
        <div className="card">
          <h4>Total Budget</h4>
          <p>1,500,000 SEK.</p>
        </div>
        <div className="card">
          <h4>Year 1 Goal</h4>
          <p>20 Active B2B Clients.</p>
          <p>5 Large Enterprises.</p>
        </div>
      </div>

      <div className="section-block">
        <h3>SWOT Highlights</h3>
        <div className="split-grid">
          <div className="card">
            <h4>Strengths</h4>
            <ul>
              <li>Clear core idea addressing a real problem.</li>
              <li>Scalable SaaS subscription model.</li>
            </ul>
          </div>
          <div className="card">
            <h4>Weaknesses</h4>
            <ul>
              <li>Dependence on external AI technology.</li>
              <li>Value of transparency can be hard to quantify financially.</li>
            </ul>
          </div>
        </div>
      </div>
    </section>
  )
}
