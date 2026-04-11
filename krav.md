# Krav beskrivning

1.När app besöks i webbläsaren ska din prototyp renderas med React

Appen renderas i root elementet via main.tsx med react.

2.React-trädet som renderas som ska bestå av minst 5st komponenter som du skrivit själv och som finns med i källkoden. (alla komponenter behöver inte renderas samtidigt)

Nu har Corporate Translator åtta componenter: Presentations sida med tre olika vy och Website delen av webbsida med 3 vyer.

3.Dina React komponenter är skrivna med JSX syntaxen.

Alla komponenter är skrivna med tsx och kompileras till jsx syntaxen.

4.Minst två av dina komponenter ska hantera ett "event" i Javascript, exempelvis från användaren.

- Translator Example har en function "Copy to clipboard" som hanterar "onClick". Trötts att Example funkar inte, "Copy to clipboard" fungerar fotfarande.

- På webbsidans LiveVoiceTranslator finns en "onClick" event som hanterar knappen och settar "IsTranslating" state.

- Translator.tsx har en onClick event som börjar översättningen efter användaren klickar på knappen.

5.Minst två av dina komponenter ska använda sig av state för att rendera tillståndsbaserad information. (i.e. "conditional rendering")

- På webbsidans LiveVoiceTranslator finns en "onClick" event som hanterar knappen och settar "IsTranslating" state och renderar olika knapp text med beroende på "IsTranslating" state.

- Knappen "Translate" i Translator.tsx i Website delen av webbsida använder conditional rendering med "Loading". Om "Loading" pågår, då visas "Translating...." tills översättningen är klar, då visas en "Output" state.

6.En av dina komponenter använder sig av en Lifecycle metod eller hook för att påverka en annan komponents tillstånd. Render räknas inte som en lifecycle metod.

- Translator.tsx in Website använder useEffect för att rendera last translated text om den finns. Det är dock samma komponent... förstod jag senare.

7.Via en av komponenterna ska användaren kunna spara information i LocalStorage.

- Translator.tsx har en knapp som sparar den sista översättningen i LocalStorage: båda Input och Output.

8.Informationen i LocalStorage används vid renderingen av React-trädet.

- När man klickar på Translator.tsx (Translator i Webbsidan), då renderas den sista översättningen man gjort.

9.I app används egen css, eller ett bibliotek för att ge dina komponenter stil och form

- Samma css som förut används med enkel stil.

10.I app används egen css för att ge dina komponenter rörelser

- Jag varit lite sugen på att göra en "Circular Reveal" animationen varje gång man klickar mellan "Website" och "Presentationen". Men det visade sig att bli ganska komplecerad. Så kanske nästa gång :)
s