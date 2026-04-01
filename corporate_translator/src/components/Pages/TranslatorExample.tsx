import { useState } from 'react';

// My "bro" between api and frontend
declare const puter: any; 

export default function TranslatorExample() {
  const [input, setInput] = useState('');
  const [output, setOutput] = useState('');
  const [loading, setLoading] = useState(false);

  const handleTranslate = async () => {
  setLoading(true);
  
  const API_KEY = import.meta.env.GEMINI_KEY;
  const API_URL = `https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash:generateContent?key=${API_KEY}`;

  try {
    const response = await fetch(API_URL, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({
        contents: [{
          parts: [{ text: `Översätt följande text (corporate-jargong till enkel tydlig språk och vise-versa) med användning av samma språk du fick. Svara bara översättning, inget mer. Text: "${input}"` }]
        }]
      })
    });

    const data = await response.json();
    const aiResponse = data.candidates[0].content.parts[0].text;
    setOutput(aiResponse);
  } catch (error) {
    setOutput("Error: Check console or API key.");
  } finally {
    setLoading(false);
  }
};
  
  return (<>
    <h1>Translator Example</h1>
    <h2>This prototype uses Gemini AI för att avkoda Corporate Language och vise versa</h2>
    <label htmlFor="input">Input </label>
    <input type="text" id="input" name="input" value={input} onChange={(e) => setInput(e.target.value) } placeholder="Enter text to translate" />
    <button onClick={handleTranslate} disabled={loading}>{loading ? 'Translating...' : 'Translate'}</button>
    <div className="output-window">
      <h2>Translated Text:</h2>
      <p className="output-text">{output}</p>
    </div>
  </>
  );
}
