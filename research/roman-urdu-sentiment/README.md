# Roman Urdu Sentiment Analysis: How Well Do LLMs Handle a Low-Resource Language?

> **Status:** 🚧 In progress

## Motivation
Roman Urdu (Urdu written in the Latin script) is widely used in Pakistan on social media, in product reviews and in customer complaints. Its spelling is not standardised (*"acha"*, *"achha"* and *"accha"* all mean "good"), and it is often mixed with English, which makes it hard for standard NLP tools. Large language models are now used everywhere, but it is unclear how well they work for languages like this.

## Research question
How well does **LLM prompting** (zero-shot and few-shot) perform on Roman Urdu sentiment classification, compared with a **classical machine learning baseline** and a **fine-tuned multilingual transformer**?

## Methods
| # | Approach | Details |
|---|---|---|
| 1 | Classical baseline | TF-IDF features + Logistic Regression |
| 2 | Fine-tuned transformer | XLM-RoBERTa, fine-tuned on the training set |
| 3 | LLM, zero-shot | The model is asked to classify sentiment with no examples |
| 4 | LLM, few-shot | The same, with a few labelled examples in the prompt |

**Evaluation:** accuracy and macro-F1 on a held-out test set, plus an error analysis of where each approach fails (spelling variation, code-mixing, sarcasm).

## Dataset
<!-- TODO: dataset name, source link, size and labels -->

## Results
<!-- TODO: fill in after experiments -->
| Approach | Accuracy | Macro-F1 |
|---|---|---|
| TF-IDF + Logistic Regression | – | – |
| XLM-RoBERTa (fine-tuned) | – | – |
| LLM zero-shot | – | – |
| LLM few-shot | – | – |

## Repository structure
```
roman-urdu-sentiment/
├── data/        # dataset (or download instructions)
├── notebooks/   # experiments (Google Colab)
└── results/     # tables, charts and the final report
```

## How to reproduce
<!-- TODO -->
