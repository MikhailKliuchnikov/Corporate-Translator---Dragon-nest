export default function Translator() {
    return (<>
    <h2>Text translator</h2>
        <section>
            <div className="translator-input">
            <p>Corporate to normal as well as vice versa!</p>
            <p>Any language works, but max input is 300 characters.</p>
            <label htmlFor="text-translator-input">Enter text:</label>
            <input id="text-translator-input" type="text" maxLength={300} minLength={5} placeholder="Your text here"/>
            <button>Translate</button>
            </div>
            <div className="translator-output">
                <label htmlFor="translator-output-result">Translated text:</label>
                <textarea id="translator-output-result" placeholder="Translation will appear here"></textarea>
            </div>
        </section>
    </>)
}