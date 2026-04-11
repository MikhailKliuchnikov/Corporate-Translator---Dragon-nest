import { useState } from "react";

export default function LiveVoiceTranslator() {

    const [isTranslating, setIsTranslating] = useState(false);

    return (<>
    <h2>Live speech translator</h2>
    <section>
        <p>Press the button, speak and the translation will appear on your screen. </p>
        <p>Then, press the button again to stop the audio translation.</p>
        <button onClick={() => setIsTranslating(!isTranslating)}>{isTranslating ? "Stop translation" : "Start translation"}</button>
        <div className="translator-output">
            <label htmlFor="live-voice-translator-output">Translated text:</label>
            <div id="live-voice-translator-output">
                <p className="output-text"> Your translated info will be displayed here.</p>
            </div>
        </div>
    </section>
    </>)
}