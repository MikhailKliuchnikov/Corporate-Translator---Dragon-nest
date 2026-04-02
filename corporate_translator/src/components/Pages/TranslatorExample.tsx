import { useState } from "react";
import { GoogleGenerativeAI } from "@google/generative-ai";

export default function TranslatorExample() {
  const [input, setInput] = useState("");
  const [output, setOutput] = useState("");
  const [loading, setLoading] = useState(false);
  const [inputLength, setInputLength] = useState(0);
  const [copyStatus, setCopyStatus] = useState("");

  const copyToClipboard = async (text: string, label: string) => {
    if (!text.trim()) {
      setCopyStatus(`Nothing to copy from ${label}.`);
      return;
    }

    try {
      await navigator.clipboard.writeText(text);
      setCopyStatus(`${label} copied.`);
    } catch {
      setCopyStatus(`Could not copy ${label}.`);
    }
  };

  const handleTranslate = async (textInput: string) => {
    setLoading(true);

    const API_KEY = import.meta.env.VITE_GEMINI_KEY;
    const genAI = new GoogleGenerativeAI(API_KEY);
    const systemInstruction: string = `
  You are a 'Corporate-to-Human' translator. 
  Your job is to strip away the buzzwords and tell the truth. 
  Keep responses short, punchy, and humorous. 
  Example: 'Synergy' -> 'Working together without fighting.'
  Be sure to provide a translation in both directions. If the input is already in simple language, translate it into corporate speak.
  Your response is only the translation.
  `;

    try {
      const model = genAI.getGenerativeModel({
        model: "gemini-2.5-flash-lite",
        systemInstruction: systemInstruction,
      });

      const result = await model.generateContent(textInput);
      const response = await result.response;
      setOutput(response.text());
    } catch (error) {
      console.error("Translation error:", error);
      setOutput("Sorry, something went wrong. Please try again.");
    } finally {
      setLoading(false);
    }
  };

  return (
    <section className="page">
      <div className="page-intro">
        <p className="section-label">Prototype</p>
        <h2>Translator Example</h2>
        <p>
          This prototype uses Gemini AI for translating Corporate Language into
          simpler text and vice versa. Try it out by entering some corporate jargon or a simple message!
        </p>
      </div>

      <div className="translator-panel">
        <strong>
          <label htmlFor="input">
            Write a message you would like to translate (10-300 characters)
          </label>
        </strong>
        <input
          type="text"
          id="input"
          name="input"
          maxLength={300}
          minLength={10}
          value={input}
          onChange={(e) => {
            setInput(e.target.value);
            setInputLength(e.target.value.length);
          }}
          placeholder="Enter text to translate"
        />
        <p>{inputLength}/300 characters</p>
        <div className="button-row">
          <button onClick={() => handleTranslate(input)} disabled={loading}>
            {loading ? "Translating..." : "Translate"}
          </button>
          <button
            type="button"
            className="button-secondary"
            onClick={() => copyToClipboard(input, "Input")}
            disabled={!input.trim()}
          >
            {copyStatus === "Input copied." ? "Input Copied" : "Copy input"}
          </button>
        </div>
      </div>

      <div className="output-window">
        <h3>Translated Text:</h3>
        <div className="output-result">
          <p className="output-text">
            {output || "Your translated text will appear here."}
          </p>
        </div>
        <div className="button-row">
          <button
            type="button"
            className="button-secondary"
            onClick={() => copyToClipboard(output, "Output")}
            disabled={!output.trim()}
          >
            {copyStatus === "Output copied." ? "Output Copied" : "Copy output"}
          </button>
        </div>
        {copyStatus && <p className="copy-status">{copyStatus}</p>}
      </div>
    </section>
  );
}
