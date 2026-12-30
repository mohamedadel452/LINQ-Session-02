# LINQ Session 02 — Operators Deep Dive & Practical Assignment (21 Queries)

⚡ **[05 LINQ - Session 02]** Complete C# Console Project ([`LINQ-Assignment02`](./LINQ-Assignment02)) solving 21 LINQ queries across Partitioning, Quantifiers, Grouping, Aggregation, Set Operators, Conversion/Element Operators, Generation & Combining + 11 Interactive HTML Deep-Dive Guides.

---

## 🌐 Interactive Study Guides (Live on GitHub Pages)

👉 **[Open Main Interactive Guide](https://mohamedadel452.github.io/LINQ-Session-02/Study_Guide/00-index.html)**

- 🌐 [00-index.html](https://mohamedadel452.github.io/LINQ-Session-02/Study_Guide/00-index.html)
- 🌐 [01-element-operators.html](https://mohamedadel452.github.io/LINQ-Session-02/Study_Guide/01-element-operators.html)
- 🌐 [02-aggregation-operators.html](https://mohamedadel452.github.io/LINQ-Session-02/Study_Guide/02-aggregation-operators.html)
- 🌐 [03-quantifiers.html](https://mohamedadel452.github.io/LINQ-Session-02/Study_Guide/03-quantifiers.html)
- 🌐 [04-partitioning-operators.html](https://mohamedadel452.github.io/LINQ-Session-02/Study_Guide/04-partitioning-operators.html)
- 🌐 [05-set-operators.html](https://mohamedadel452.github.io/LINQ-Session-02/Study_Guide/05-set-operators.html)
- 🌐 [06-grouping-and-joining.html](https://mohamedadel452.github.io/LINQ-Session-02/Study_Guide/06-grouping-and-joining.html)
- 🌐 [07-generation-and-conversion.html](https://mohamedadel452.github.io/LINQ-Session-02/Study_Guide/07-generation-and-conversion.html)
- 🌐 [08-combining-operators.html](https://mohamedadel452.github.io/LINQ-Session-02/Study_Guide/08-combining-operators.html)
- 🌐 [practice.html](https://mohamedadel452.github.io/LINQ-Session-02/Study_Guide/practice.html)
- 🌐 [resources.html](https://mohamedadel452.github.io/LINQ-Session-02/Study_Guide/resources.html)

---

## 💻 Assignment Solutions (`LINQ-Assignment02/LinqQuestions.cs`)

| Section | Questions | LINQ Operators Applied |
| :--- | :--- | :--- |
| **Partitioning** | Q01 – Q03 | `OrderByDescending().Take(3)`, `Skip((page - 1) * size).Take(size)`, `OrderBy().TakeWhile(...)` |
| **Quantifiers** | Q04 – Q05 | `Where().All(...)` (short-circuiting), `Contains(...)` |
| **Grouping** | Q06 – Q09 | `GroupBy`, `GroupBy` with element selector, `GroupBy().Where(g => g.Count() > 3)`, Query Syntax `group ... by ... into g` + nested `Sum` |
| **Aggregation** | Q10 – Q11 | `Sum`, `Min`, `Max` |
| **Set Operators** | Q12 – Q14 | `Distinct`, `Except`, `Except(..., StringComparer.OrdinalIgnoreCase)` |
| **Conversion & Element** | Q15 – Q17 | `ToDictionary(p => p.ProductID)` + `TryGetValue`, `First`, `FirstOrDefault` |
| **Generation** | Q18 – Q19 | `Enumerable.Range(1, 12)` & `Enumerable.Range(1, 30)` |
| **Combining** | Q20 – Q21 | `Concat` & `Zip` |

---

🔗 **Full .NET & Database Engineering Portfolio:** [github.com/mohamedadel452](https://github.com/mohamedadel452)
