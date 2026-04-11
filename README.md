# Corporate Translator

Presentation made of 3 component-pages - short buisness plan summary/pitch, short description of how the project I will be building in the course will look like and a very simple demo version of the translator that uses Gemini AI.

## Innehållet

- Versioning
- How to start locally
- Link to Digital Ocean

## Versioning

- `main`: latest submitted release
- `development`: ongoing work
- `v1.0.0`: Inlämning 1
- `v2.0.0`: Inlämning 2

## How To Start

### Local development

```bash
cd corporate_translator
npm install
npm run dev 
```

### Production build

```bash
cd corporate_translator
npm run build
npm run preview
Open the local URL shown by Vite, usually http://localhost:5173.
```

### Digital Ocean deployment

Note: Translator in the presentation part used a Vercel function and it has been deleted since app migrated to DO. So it is left as legacy, but the translator feature does not work.

[This is the Digital Ocean deployment!](https://corporate-translator-6zroz.ondigitalocean.app) translation example dock funkar ej på Digital Ocean (funkar inte än i alla fall för att den använder en vercel function, men sedan Uppgift 2 är vara en vy då lämnar jag koden så länge)
