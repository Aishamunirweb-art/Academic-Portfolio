# Roman Urdu Sentiment Analysis: How Well Do LLMs Handle a Low-Resource Language?

> **Status:** 🚧 In progress — data preparation, classical baselines and XLM-RoBERTa done; LLM prompting experiments next.

## Motivation
Roman Urdu (Urdu written in the Latin script) is widely used in Pakistan on social media, in product reviews and in customer complaints. Its spelling is not standardised (*"acha"*, *"achha"* and *"accha"* all mean "good"), and it is often mixed with English, which makes it hard for standard NLP tools. Large language models are now used everywhere, but it is unclear how well they work for languages like this.

## Research question
How well does **LLM prompting** (zero-shot and few-shot) perform on Roman Urdu sentiment classification, compared with a **classical machine learning baseline** and a **fine-tuned multilingual transformer**?

## Dataset
**RUSAD — Roman Urdu Sentiment Analysis Dataset** (UCI Machine Learning Repository): 11,000 Roman Urdu reviews labelled positive or negative.

> Mehmood, K., Essam, D., & Malik, M. (2018). *Roman Urdu Sentiment Analysis Dataset (RUSAD)* [Dataset]. UCI Machine Learning Repository. https://doi.org/10.24432/C59046

**Cleaning:** removed 1 row with an invalid label and 16 duplicate reviews, and lowercased the text.

| | Reviews | Positive | Negative |
|---|---|---|---|
| After cleaning | 10,973 | 5,682 | 5,291 |
| Train (80%, stratified) | 8,778 | 4,545 | 4,233 |
| Test (20%, stratified) | 2,195 | 1,137 | 1,058 |

The same fixed split (`random_state=42`) is used for every method, so all results are directly comparable.

## Methods
| # | Approach | Details | Status |
|---|---|---|---|
| 1a | Classical baseline (words) | TF-IDF on word 1–2 grams + Logistic Regression | ✅ Done |
| 1b | Classical baseline (characters) | TF-IDF on character 3–5 grams + Logistic Regression | ✅ Done |
| 2 | Fine-tuned transformer | XLM-RoBERTa base, fine-tuned for 3 epochs (lr 2e-5, batch 16, max 128 tokens) | ✅ Done |
| 3 | LLM, zero-shot | The model classifies sentiment with no examples | 🔜 Next |
| 4 | LLM, few-shot | The same, with a few labelled examples in the prompt | 🔜 Planned |

**Evaluation:** accuracy and macro-F1 on the held-out test set, plus an error analysis of where each approach fails.

## Results so far
| Approach | Accuracy | Macro-F1 |
|---|---|---|
| TF-IDF (word 1–2 grams) + LR | 0.8041 | 0.8041 |
| TF-IDF (char 3–5 grams) + LR | 0.8178 | 0.8177 |
| XLM-RoBERTa (fine-tuned) | **0.8219** | **0.8213** |
| LLM zero-shot | – | – |
| LLM few-shot | – | – |

## Early observations
1. **Character n-grams slightly beat word n-grams** (+1.4 points macro-F1). This fits the idea that sub-word features cope better with Roman Urdu's spelling variation. It is a single split, so the difference should be confirmed with repeated splits.
2. **Both baselines miss more positive reviews than negative ones**: the word model labels 260 positive reviews as negative but only 170 negative reviews as positive (char model: 225 vs 175).
3. **The dataset contains some label noise**: a few reviews labelled positive read as clearly negative. This will be part of the error analysis.
4. **The large multilingual model gains very little.** Fine-tuned XLM-RoBERTa (~280M parameters, 8 minutes on a T4 GPU) beats the character TF-IDF baseline (trained in seconds) by only +0.36 points macro-F1. A likely reason is that Roman Urdu is rare in XLM-R's pre-training data.
5. **XLM-R makes the opposite kind of mistake.** Unlike the TF-IDF models, it labels more negative reviews as positive (219) than positive reviews as negative (172), which suggests the two kinds of model learn different cues.

*Note:* XLM-R was trained on 90% of the training set (10% held out for validation and model selection); the TF-IDF models used the full training set. The test set was used only once, for the final evaluation.

## Repository structure
```
roman-urdu-sentiment/
├── notebooks/
│   └── 01_data_and_baselines.ipynb   # loading, cleaning, split, TF-IDF baselines, XLM-RoBERTa
└── README.md
```

## How to reproduce
Open [`notebooks/01_data_and_baselines.ipynb`](notebooks/01_data_and_baselines.ipynb) in Google Colab and run all cells. The notebook downloads RUSAD from UCI automatically. For the XLM-RoBERTa part, first switch the runtime to a GPU (Runtime → Change runtime type → T4 GPU).
