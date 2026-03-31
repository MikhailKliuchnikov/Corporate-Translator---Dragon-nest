import { useState } from 'react';

export default function TranslatorExample() {
  const [inputText, setInputText] = useState("We need to leverage our synergies to shift the paradigm before end of play.");
  const [translatedText, setTranslatedText] = useState("");

  const handleTranslate = () => {
    // Simulated API call / dummy translation
    if (inputText.toLowerCase().includes("synergies")) {
      setTranslatedText("Vi måste samarbeta bättre för att förändra vårt arbetssätt innan dagen är slut.");
    } else {
      setTranslatedText("Översättning saknas för denna fras. (Prototyp)");
    }
  };

  return (
    <div className="translator-example page-content">
      <h2>Prova Corporate Translator (Prototyp)</h2>
      <p>Klistra in en mening med corporate-jargong nedan för att se hur appen fungerar i praktiken.</p>
      
      <div className="translator-box" style={{ marginTop: '20px', display: 'flex', flexDirection: 'column', gap: '15px', maxWidth: '500px' }}>
        <label htmlFor="corporate-input" style={{ fontWeight: 'bold' }}>Corporate Jargong:</label>
        <textarea 
          id="corporate-input"
          value={inputText}
          onChange={(e) => setInputText(e.target.value)}
          rows={4}
          style={{ width: '100%', padding: '10px', borderRadius: '5px', border: '1px solid #ccc' }}
        />
        
        <button 
          onClick={handleTranslate}
          style={{ padding: '10px 20px', backgroundColor: '#0056b3', color: 'white', border: 'none', borderRadius: '5px', cursor: 'pointer', fontWeight: 'bold' }}
        >
          Översätt till klarspråk
        </button>

        {translatedText && (
          <div style={{ marginTop: '20px', padding: '15px', backgroundColor: '#e9ecef', borderRadius: '5px', borderLeft: '4px solid #28a745' }}>
            <strong>Klarspråk:</strong>
            <p style={{ margin: '10px 0 0 0' }}>{translatedText}</p>
          </div>
        )}
      </div>
    </div>
  );
}