# Corporate Translator

Presentation made of 3 component-pages - short buisness plan summary/pitch, short description of how the project I will be building in the course will look like and a very simple demo version of the translator that uses Gemini AI.

## Innehållet

- How the version system works [new]
- How to start on Vercel
- How to start manually

## How the version system works

Every completed version is stored in Git Releases with a tag, for example: Inlämning 1: Setup = Release v1.0.0

Besides that, another branch called **development** is created and on that branch one is working on further inlämningar while main branch is only for the released latest version.

## How To Start

Projektet finns deployat på Vercel och den deployade versionen rekommenderas för granskning.
För lokal körning av frontend används `npm run dev`.
För att även köra översättningsfunktionen lokalt krävs `npx vercel dev`, eftersom `/api/translate` är implementerad som en Vercel Function.
Mera om hur att starta de båda:

### Vercel & Digital Ocean deployment

**Since my 3-rd page is an example of translator, I found it convinient (and I really wanted to test how it is done) to deploy it on Vercel with a usage of vercel function for a little bit of backend to hide my API_KEY. So if you want to check out if it works or not with just one click of a button: [There it is! My Corporate Translator presentation on Vercel](https://corporate-translator-dragon-nest.vercel.app/)**
[This is the Digital Ocean deployment!](https://corporate-translator-6zroz.ondigitalocean.app) translation example dock funkar ej på Digital Ocean (funkar inte än i alla fall för att den använder en vercel function, men sedan Uppgift 2 är vara en vy då lämnar jag koden så länge)

### Locally

And because I used a Vercel function in my api/translate.ts in order to hide my API_KEY during deployment, I kinda have very little idea how to make it run locally again.

First of all, create an .env file and create a variable GEMINI_API_KEY. The key itself I am sending in Canvas as bifoga with project link.

Go to terminal, where the corporate_translator_dragon-nest is located, run to install dependencies:

```bash
npm install 
```

Since the app in it's now form is using Vercel as platform, it gets problematic to run locally. One would need to run it via Vercel's CLI

```bash
npx vercel dev
```

Then one needs to confirm the account (or at least I had to do so) for the locally run project on Vercel. 

And afterwards it should be working as intended with locally run Vercel enviroment to properly test and run api/translate.ts code!
(At least I think it should be doing that 😅)