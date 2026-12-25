# Ayesha Muneer — Academic Portfolio

**BS Computer Science (Final Year), COMSATS University Islamabad, Pakistan**
Prospective MS student in **Artificial Intelligence**

📄 [Download my CV](CV/Ayesha_Muneer_CV.pdf) · ✉️ [aisha.munir.web@gmail.com](mailto:aisha.munir.web@gmail.com) · 🔗 [LinkedIn](https://www.linkedin.com/in/ayesha-muneer-405b97396/) · 🌐 [Portfolio](https://ayeshamuneer-portfolio.vercel.app/)

---

## 🔬 Research interests
- **Natural Language Processing and Large Language Models**
- **Low-resource languages**, especially Urdu and Roman Urdu
- Machine Learning applications
- Intelligent software systems

Millions of people in Pakistan write online in **Roman Urdu** (Urdu written in the Latin script), yet most AI tools handle it poorly. I'm interested in how modern language models can be applied to and evaluated on languages like this.

---

## 📂 What's in this repository

| Folder | Contents |
|---|---|
| [`research/roman-urdu-sentiment`](research/roman-urdu-sentiment) | Research project (experiments complete): comparing classical ML, a fine-tuned multilingual transformer and LLM prompting for Roman Urdu sentiment analysis, plus a contamination test on newly collected data |
| [`projects/SchedLang`](projects/SchedLang) | A domain-specific language and four-phase compiler for university timetables (C#) |
| [`projects/BidStream`](projects/BidStream) | Final Year Project: a real-time online auction platform (MERN, Socket.IO) |
| [`CV`](CV) | My latest CV |

---

## 🧪 Research project
### Roman Urdu Sentiment Analysis: How Well Do LLMs Handle a Low-Resource Language?
**Research question:** How well does LLM prompting (zero-shot and few-shot) work for Roman Urdu sentiment classification, compared with a classical baseline and a fine-tuned multilingual transformer?

| Approach | Method |
|---|---|
| Classical baseline | TF-IDF + Logistic Regression |
| Fine-tuned transformer | XLM-RoBERTa |
| LLM prompting | Zero-shot and few-shot prompting |

**Key result:** on the public RUSAD benchmark, a prompted LLM with no task-specific training (Gemini 3.5 Flash-Lite) reached **90.8% accuracy**, beating a fine-tuned XLM-RoBERTa (83.0%) by about 8 points (McNemar p = 0.0001). To test for data contamination, I collected and labelled **165 new Roman Urdu YouTube comments from Nov–Dec 2026**: there the LLM's advantage **disappeared** (80–82% vs 81%, p = 0.86), while the other models dropped only 2–4 points. This is consistent with benchmark contamination, though domain shift is an alternative explanation.

➡️ [Full results, significance tests and limitations](research/roman-urdu-sentiment)

---

## 🛠️ Software projects
**SchedLang: timetable language and compiler** · C#, .NET, Windows Forms
- Hand-written lexer and LL(1) recursive-descent parser with error recovery, without generator tools
- Symbol table and semantic analysis detecting room, teacher and section clashes
- HTML code generation; all 27 automated tests pass

➡️ [Project details](projects/SchedLang)

**BidStream: real-time auction platform (Final Year Project)** · React, Node.js, Express, MongoDB, Socket.IO
- Role-based access for buyers, sellers and admins
- Real-time bidding with an anti-sniping mechanism
- Secure authentication with JWT, bcrypt and Google OAuth

➡️ [Project details](projects/BidStream)

---

## 🎓 Education
**BS Computer Science**, COMSATS University Islamabad, Vehari Campus (2023 – 2027, expected)
Selected coursework: Calculus (A), Multivariable Calculus (A), Design and Analysis of Algorithms (A−), Linear Algebra, Data Structures, Artificial Intelligence, Machine Learning, Probability and Statistics

## 💻 Skills
**Programming:** Python, C#, JavaScript, TypeScript, SQL
**Web:** React, Node.js, Express, MongoDB, PostgreSQL, Socket.IO
**Tools:** Git, GitHub, Figma
