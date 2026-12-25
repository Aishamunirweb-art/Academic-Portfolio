# Roman Urdu Sentiment Analysis: How Well Do LLMs Handle a Low-Resource Language?

> **Status:** ✅ Experiments complete, including a fresh-data contamination test · 📝 write-up in progress

## TL;DR
On the public RUSAD benchmark, a **prompted LLM with no task-specific training (Gemini 3.5 Flash-Lite) beat a fine-tuned XLM-RoBERTa by 6–8 points of accuracy** (McNemar, p ≤ 0.004). To test whether this advantage came from the LLM having seen the benchmark before, I collected and labelled **165 new Roman Urdu YouTube comments written in November–December 2026**. On this fresh data the **LLM's advantage disappeared** (Gemini 0.80–0.82 vs XLM-R 0.81, p ≥ 0.86), while the classical and fine-tuned models dropped only 2–4 points. This is consistent with possible benchmark contamination, although domain shift and the small sample are alternative explanations.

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

### 4. Contamination test on fresh data (165 YouTube comments, Nov–Dec 2026)
RUSAD has been public since 2018, so the LLM may have seen it during pre-training. To check this, I built a small new test set that cannot have been in any pre-training data:

- **Collection:** comments posted on or after 1 November 2026 under recent Pakistani YouTube videos in four topics (mobile reviews, dramas, food vlogs, cricket), collected with the YouTube Data API v3 and filtered for Roman Urdu. 567 candidate comments; no usernames were stored.
- **Labelling:** I labelled the first 300 comments by hand into positive, negative, neutral, mixed/unclear, or off-topic. Only clear positive and negative comments were kept: **165 comments (117 positive, 48 negative)**.
- **Label reliability:** a second annotation of the first 215 comments gave **86% agreement and Cohen's κ = 0.66** on the comments both annotators judged as positive or negative (κ = 0.32 for positive / negative / other). The second annotator was an LLM (Claude), not a human, and had seen the first annotator's labels before annotating, so this is a rough check only.
- **Models:** the same models as above, trained on RUSAD only, with no retraining on the new data. The TF-IDF models were retrained with `max_iter=2000` (RUSAD test accuracy 0.8005 / 0.8150, close to section 1).

| Approach | RUSAD sample (400) | Fresh comments (165) | 95% CI (Wilson) | Macro-F1 (fresh) | Unknown |
|---|---|---|---|---|---|
| TF-IDF word + LR | 0.800 | 0.782 | 0.713 – 0.838 | 0.757 | 0 |
| TF-IDF char + LR | 0.815 | 0.776 | 0.706 – 0.833 | 0.759 | 0 |
| XLM-RoBERTa (fine-tuned) | 0.830 | **0.812** | 0.746 – 0.864 | 0.788 | 0 |
| Gemini 3.5 Flash-Lite, zero-shot | 0.893 | **0.818** | 0.752 – 0.870 | 0.805 | 5 |
| Gemini 3.5 Flash-Lite, few-shot (6) | 0.908 | **0.800** | 0.732 – 0.854 | 0.825 | 15 |

Excluding unknown answers, Gemini reached 0.844 (zero-shot, n = 160) and 0.880 (few-shot, n = 150).

| Comparison (fresh comments, exact McNemar) | Only first right | Only second right | p-value | Result |
|---|---|---|---|---|
| Gemini zero-shot vs XLM-R | 19 | 18 | 1.000 | not significant |
| Gemini few-shot vs XLM-R | 15 | 17 | 0.860 | not significant |
| XLM-R vs TF-IDF char | 21 | 15 | 0.405 | not significant |

Accuracy by topic (37–52 comments per topic, so these are trends only):

| Topic | TF-IDF word | TF-IDF char | XLM-R | Gemini zero-shot | Gemini few-shot |
|---|---|---|---|---|---|
| Cricket | 0.730 | 0.730 | 0.838 | 0.757 | 0.757 |
| Drama | 0.805 | 0.829 | 0.732 | 0.878 | 0.829 |
| Food | 0.686 | 0.657 | 0.771 | 0.857 | 0.886 |
| Mobile | 0.865 | 0.846 | 0.885 | 0.788 | 0.750 |

## Findings
1. **Prompting beats fine-tuning here.** With no Roman Urdu training at all, Gemini outperformed XLM-RoBERTa fine-tuned on ~7,900 reviews by 6.3 (zero-shot) and 7.8 (few-shot) accuracy points, and both differences are significant.
2. **The large multilingual encoder adds little over n-grams.** XLM-R beat character TF-IDF by only 0.4 points on the full test set, and the difference is not significant on the 400-review sample. Roman Urdu is probably rare in XLM-R's pre-training data.
3. **Few-shot examples helped only slightly** (+1.5 points, not significant).
4. **Character n-grams vs word n-grams:** characters were slightly better (+1.4 points macro-F1 on the full test set), which fits Roman Urdu's spelling variation, but the difference is not significant.
5. **The LLM's advantage did not survive on fresh data.** Gemini fell 7–11 points from RUSAD to the new comments, compared with 2–4 points for the TF-IDF models and XLM-R, and its significant lead over XLM-R (p = 0.0001) became no difference at all (p = 0.86). This is what benchmark contamination would predict, but it is not proof: the new data also differs in domain (YouTube comments instead of product reviews).
6. **The LLM sometimes refuses to choose.** With few-shot prompting Gemini gave no clear label for 15 of 165 fresh comments (9%); on the comments it did label, it was 88% accurate.
7. **Results vary by topic.** Gemini did best on food and drama comments but worst on mobile reviews, which often mix praise and complaints (*"battery achi hai lekin price zyada hai"*).
8. **Different error patterns:** both TF-IDF models label more positive reviews as negative (word: 260 vs 170; char: 225 vs 175 on the full test set), while XLM-R does the opposite (219 negative reviews labelled positive vs 172 the other way).

## Limitations
- **Possible data contamination.** RUSAD has been public since 2018, so the LLM may have seen some of these reviews during pre-training. The fresh-data test (section 4) supports this concern but cannot separate contamination from domain shift.
- **Small fresh test set.** 165 comments (confidence intervals of about ±6 points), labelled mainly by one person; "no significant difference" does not mean the methods are equal.
- **Weak reliability check.** The second annotator was an LLM, not an independent human, and was not blind to the first annotator's labels.
- **Class imbalance in the fresh data** (71% positive), which is why macro-F1 is reported alongside accuracy.
- **Sample size.** The five-way comparison uses 400 reviews (confidence intervals of about ±3–4 points). Differences of 1–2 points between similar methods should not be over-interpreted.
- **Label noise.** Some reviews labelled positive read as clearly negative, which caps the accuracy any method can reach.
- **Single split and seed.** Results come from one train/test split; repeated splits would give more reliable estimates.
- **Unequal training data.** XLM-R was trained on 90% of the training set (10% for validation); the TF-IDF models used all of it.
- **One LLM, one prompt.** Other models or prompt wordings may give different results.

## Next steps
- Separate contamination from domain shift: collect fresh *product reviews* (same domain as RUSAD), and test the models on old YouTube comments from before the LLM's training cutoff.
- Label more of the 567 collected comments and add an independent human second annotator.
- Error analysis of the reviews that all models get wrong (label noise vs genuinely hard cases such as sarcasm and code-mixing).
- Repeat with several random splits and other open LLMs.

## Repository structure
```
roman-urdu-sentiment/
├── notebooks/
│   ├── 01_data_and_baselines.ipynb   # RUSAD: TF-IDF, XLM-RoBERTa, LLM prompting, significance tests, fresh-data test
│   └── 02_new_data_collection.ipynb  # collecting fresh Roman Urdu YouTube comments (YouTube Data API v3)
├── data/
│   ├── fresh_youtube_labels.csv      # 165 fresh comments: comment_id, video_id, date, topic, label
│   └── second_annotation_215.csv     # two annotations of the first 215 comments (for Cohen's kappa)
└── README.md
```

## How to reproduce
Open [`notebooks/01_data_and_baselines.ipynb`](notebooks/01_data_and_baselines.ipynb) in Google Colab and run all cells. The notebook downloads RUSAD from UCI automatically. For XLM-RoBERTa, switch the runtime to a GPU (Runtime → Change runtime type → T4 GPU). The LLM part uses Colab's built-in `google.colab.ai` library; available models can differ between accounts.

The fresh comments are shared as YouTube comment IDs with labels, not as text, in line with YouTube's terms; the text can be retrieved with the YouTube Data API (`commentThreads` / `comments.list`). Notebook 2 needs your own YouTube Data API key, stored in Colab Secrets as `YT_API_KEY`.
