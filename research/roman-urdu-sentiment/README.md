# Roman Urdu Sentiment Analysis: How Well Do LLMs Handle a Low-Resource Language?

> **Status:** ✅ Experiments complete · 📝 write-up in progress

## TL;DR
On Roman Urdu sentiment classification, a **prompted LLM with no task-specific training (Gemini 3.5 Flash-Lite) beat a fine-tuned XLM-RoBERTa by 6–8 points of accuracy**, and the difference is statistically significant (McNemar, p ≤ 0.004). The fine-tuned transformer itself was **not** significantly better than a character n-gram TF-IDF baseline. Possible data contamination is the main caveat (see Limitations).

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

The same fixed split (`random_state=42`) is used for every method.

## Methods
| # | Approach | Details |
|---|---|---|
| 1a | Classical baseline (words) | TF-IDF on word 1–2 grams + Logistic Regression |
| 1b | Classical baseline (characters) | TF-IDF on character 3–5 grams + Logistic Regression |
| 2 | Fine-tuned transformer | XLM-RoBERTa base, 3 epochs, lr 2e-5, batch 16, max 128 tokens; best epoch chosen on a 10% validation split of the training set |
| 3 | LLM, zero-shot | `google/gemini-3.5-flash-lite` via `google.colab.ai`; instruction only |
| 4 | LLM, few-shot | The same model with 6 labelled examples (3 positive, 3 negative) from the training set in the prompt |

LLM answers were mapped to positive/negative; an answer that was neither was counted as wrong ("unknown").

## Results

### 1. Full test set (2,195 reviews)
| Approach | Accuracy | Macro-F1 |
|---|---|---|
| TF-IDF (word 1–2 grams) + LR | 0.8041 | 0.8041 |
| TF-IDF (char 3–5 grams) + LR | 0.8178 | 0.8177 |
| XLM-RoBERTa (fine-tuned) | 0.8219 | 0.8213 |

### 2. All five methods on the same stratified sample of 400 test reviews
Running the LLM on all 2,195 reviews was too slow for the free tier, so all methods were compared on the same 400-review stratified sample of the test set.

| Approach | Accuracy | 95% CI (Wilson) | Macro-F1 | Unknown answers |
|---|---|---|---|---|
| TF-IDF word + LR | 0.8000 | 0.758 – 0.836 | 0.8000 | 0 |
| TF-IDF char + LR | 0.8150 | 0.774 – 0.850 | 0.8150 | 0 |
| XLM-RoBERTa (fine-tuned) | 0.8300 | 0.790 – 0.864 | 0.8298 | 0 |
| Gemini 3.5 Flash-Lite, zero-shot | 0.8925 | 0.858 – 0.919 | 0.8958 | 3 |
| **Gemini 3.5 Flash-Lite, few-shot (6)** | **0.9075** | **0.875 – 0.932** | **0.9086** | 1 |

### 3. Significance tests (exact McNemar test, same 400 reviews)
| Comparison | Only first right | Only second right | p-value | Result |
|---|---|---|---|---|
| Gemini few-shot vs XLM-R | 45 | 14 | 0.0001 | **significant** |
| Gemini zero-shot vs XLM-R | 48 | 23 | 0.0041 | **significant** |
| Gemini few-shot vs Gemini zero-shot | 9 | 3 | 0.1460 | not significant |
| XLM-R vs TF-IDF char | 33 | 27 | 0.5190 | not significant |
| TF-IDF char vs TF-IDF word | 21 | 15 | 0.4050 | not significant |

## Findings
1. **Prompting beats fine-tuning here.** With no Roman Urdu training at all, Gemini outperformed XLM-RoBERTa fine-tuned on ~7,900 reviews by 6.3 (zero-shot) and 7.8 (few-shot) accuracy points, and both differences are significant.
2. **The large multilingual encoder adds little over n-grams.** XLM-R beat character TF-IDF by only 0.4 points on the full test set, and the difference is not significant on the 400-review sample. Roman Urdu is probably rare in XLM-R's pre-training data.
3. **Few-shot examples helped only slightly** (+1.5 points, not significant).
4. **Character n-grams vs word n-grams:** characters were slightly better (+1.4 points macro-F1 on the full test set), which fits Roman Urdu's spelling variation, but the difference is not significant.
5. **Different error patterns:** both TF-IDF models label more positive reviews as negative (word: 260 vs 170; char: 225 vs 175 on the full test set), while XLM-R does the opposite (219 negative reviews labelled positive vs 172 the other way).

## Limitations
- **Possible data contamination.** RUSAD has been public since 2018, so the LLM may have seen some of these reviews during pre-training, which could inflate its scores. This cannot be ruled out with this setup.
- **Sample size.** The five-way comparison uses 400 reviews (confidence intervals of about ±3–4 points). Differences of 1–2 points between similar methods should not be over-interpreted.
- **Label noise.** Some reviews labelled positive read as clearly negative, which caps the accuracy any method can reach.
- **Single split and seed.** Results come from one train/test split; repeated splits would give more reliable estimates.
- **Unequal training data.** XLM-R was trained on 90% of the training set (10% for validation); the TF-IDF models used all of it.
- **One LLM, one prompt.** Other models or prompt wordings may give different results.

## Next steps
- Test for contamination, e.g. on newly collected Roman Urdu reviews written after the model's training cutoff.
- Error analysis of the reviews that all models get wrong (label noise vs genuinely hard cases such as sarcasm and code-mixing).
- Repeat with several random splits and other open LLMs.

## Repository structure
```
roman-urdu-sentiment/
├── notebooks/
│   └── 01_data_and_baselines.ipynb   # data, TF-IDF baselines, XLM-RoBERTa, LLM prompting, significance tests
└── README.md
```

## How to reproduce
Open [`notebooks/01_data_and_baselines.ipynb`](notebooks/01_data_and_baselines.ipynb) in Google Colab and run all cells. The notebook downloads RUSAD from UCI automatically. For XLM-RoBERTa, switch the runtime to a GPU (Runtime → Change runtime type → T4 GPU). The LLM part uses Colab's built-in `google.colab.ai` library; available models can differ between accounts.
