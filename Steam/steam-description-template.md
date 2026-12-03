# Steam Workshop Description Template

## Use when

Use this template only when the user explicitly requests a template-backed Steam Workshop description. Create or update `steam-description.md` in the project root.

## Evidence

Inspect the mod and user-provided notes. Use only confirmed features, game versions, dependencies, compatibility, multiplayer behavior, save safety, authors, links, and license information.

## Brief

Before drafting, write a short internal brief. Keep it out of `steam-description.md`.

- **Reader:** a player skimming the Workshop who decides from the opening lines whether to scroll on. Note what they are likely to doubt, such as balance, performance or save safety.
- **Why:** the problem in the player's game that the mod fixes, as the player would put it, such as "one raid hands my tribal colony assault rifles". Add what the player keeps or gains that the obvious fix would lose, and, when other mods cover the same ground, why a player would pick this one. A page that lists features without this answers what the mod does but not why to install it.
- **Messages:** at most three things the reader should remember, led by the why. Other details belong in the topic sections.
- **Their words:** the in-game names players see, not internal defNames or codenames.
- **Hook:** one sentence of about 15 words that says, in "you" terms, what the player's game becomes with the mod. Ground it in the why, either by naming the problem or by describing the game without it. Use no figures or version numbers.
- **No-go list:** spoilers, unconfirmed claims, and content that only appears with a DLC or option the reader may not have.

Check the finished description against the brief.

## Format

Write Steam BBCode, not Markdown:

- Headers: `[h2]Heading[/h2]` for every section, because the larger h1 size overwhelms a page of short sections
- Bold: `[b]text[/b]`
- Italic: `[i]text[/i]`
- Lists: `[list][*]First item[*]Second item[/list]`
- Links: `[url=https://example.com]Link text[/url]`
- Images: `[img]https://example.com/image.png[/img]`
- Linked images: `[url=https://example.com][img]https://example.com/image.png[/img][/url]`
- Divider: `[hr][/hr]`

Steam limits a description to 8,000 characters, and BBCode tags count toward that limit. Treat it as a ceiling, not a target: aim for about half, with each fact said once. Players read a long page as information overload and, from modders, as a sign of AI writing (Progression Discord feedback on Loot Scavenging, 2026-12-02; its page went from 7,500 to 4,000 characters). Detail about individual settings belongs in the mod's settings tooltips, not on the page. `preview-workshop.py` reports the length and warns when it is over.

Keep release notes out of the description. Put them in Steam's Change Notes for each update.

## Default section order

The page follows this reader-first order. The names say what goes where and are not heading text. Omit only the parts marked as conditional:

1. Opening
2. Topic sections
3. Settings, when applicable
4. Requirements and compatibility, when applicable
5. Fork history, required for forks
6. Credits and license
7. AI disclosure, when the author provides one
8. Links, when present

The opening is the hook paragraph with no heading above it, then any intro images, then the version block. Each topic section has its own h2 heading named after a thing the mod does, in the player's words, such as "Scrap", "Loot stays on the body" or "How wealth is weighted". Never use "Description", "Features" or "How to use" as headings: the opening already describes the mod, and a topic name tells a skimming reader more than a generic label. Usage goes under the feature it belongs to, not in a separate section that repeats the features.

Say each fact once across the page. Merge short parts: requirements, compatibility, load order, multiplayer and save safety go in one list under one heading, and the license is a short paragraph under Credits, or under its own heading when there are no credits.

A status line, when it applies, sits above the opening and is not a section. The opening and topic sections must come first. Dependencies must appear after the topic sections. Fork history, credits and license must remain below the player-facing sections. When present, Links must be the final section.
## Section guidance

### Status line

Add one bold line above the opening paragraph only when the page's status would change a player's decision to subscribe:

- **Fork or continuation:** name the original mod with a link and its author, state the supported game versions, and say where to report problems so players do not contact the original author.
- **Obsolete or superseded:** say what replaced the mod, such as a base-game update or another mod, and link the replacement when one exists.
- **Discontinued or up for adoption:** say that updates have stopped and the last supported game version.

Keep it to one or two sentences. Leave the detail to the fork history or the opening. Omit the line for an actively maintained original mod.

```text
[b]Unofficial continuation of [url={original-url}]{original-name}[/url] by {original-author} for RimWorld {game-versions}. Please report problems here, not to the original author.[/b]
```

Use confirmed values only. If a value cannot be confirmed, leave that clause out instead of adding a placeholder.

### Opening

State what the mod changes and how that affects the player, in one or two paragraphs with no heading above them. Keep the summary concise and evidence-based.

Open with the brief's hook so the player benefit comes first. Make the why plain within the first paragraph: the problem, how the mod answers it, and what the player still gets. Write it as plain sentences, not as "The problem / The solution / The options" headings, which players read as a business presentation. Mechanics such as triggers and exceptions come after it. When choice among similar mods matters, a short second paragraph can say what sets this one apart, such as how configurable it is. Lore or background can follow.

Say what the mod does and stop. Answer a doubt only when players have raised it or it decides whether they subscribe, such as save safety. Sentences that head off every possible misreading ("so a raid does not destroy medicine", "your colonists keep their gear too") make the page longer and cost trust.

Keep the opening to the brief's messages. Limit any list here to about five items. Move longer supporting lists, such as balance details, into the topic section they belong to, so the version block and the first topic stay near the top.

After the opening paragraph and any intro images, directly before the first heading, include this block, the same on every page:

```text
[b]Mod version:[/b] {mod-version}
[b]Game versions:[/b] {game} {game-versions}
[b]Languages:[/b] {languages}
```

- `{mod-version}`: the mod release version from authoritative project release metadata for the artifact being published, such as `About.xml` `<modVersion>` for RimWorld or `mod.json.version` for Wayward. Preserve the complete version, including any prerelease suffix.
- `{game} {game-versions}`: the game name and the versions the mod declares, such as `RimWorld 1.6 and 1.7` from `<supportedVersions>`. Omit the line when the project declares none.
- `{languages}`: every language the mod ships, from its language folders or localization files. Write each in its own script with the English name in parentheses, such as `简体中文 (Simplified Chinese)`, with English plain. Add no note about how the translations were made.

Keep the block's facts out of the rest of the page: no second version line, and no requirement bullet that only restates the game version. Refresh the block whenever the release version or shipped languages change, and keep exactly one `Mod version` line. If the mod version cannot be established from authoritative evidence, omit the declaration and report the missing evidence; never leave a placeholder or infer the mod version from a game version or update date.

### Topic sections

Give each main thing the mod does its own section, named for that thing. Explain what it does with the mechanic or number that supports each claim, then how the player uses it: menus, controls, hotkeys, setup steps, or what happens automatically. Put the section's image or clip beside the text it shows. Keep the instructions concise and evidence-based.

Use a list where items are parallel, such as outcomes a player can choose between, and prose elsewhere. Start list items with plain words, not a bold label on every item; players called that pattern out as AI-written.

A mod that does one small thing can use a single topic section. Don't add a catch-all "Features" list that repeats the topic sections.

### Settings

Include this section when the mod has a settings window. Say where the settings are and name the few that change how the mod plays. Do not walk through every setting: for a highly configurable mod that section would outgrow the rest of the page, and the settings screen already explains them.

Show the settings window as an image in this section. Capture it opened from the game's main menu, so no save is needed, with default values, and crop it to the settings window alone: no menu behind it, desktop or game UI around it. Keep the file as `docs/images/workshop/settings.png` and host it like the page's other images. Retake it when the settings change. When the window scrolls, capture the top of it rather than stitching captures together.

### Requirements and compatibility

One heading, such as "Requirements and compatibility", and one list. Keep it below the topic sections even when a dependency is mandatory.

List each game expansion, framework, library, companion mod or special setup the mod needs, and whether each expansion is required or only adds optional content. Also link every required Workshop item in the item's Required Items sidebar, because mod managers and Workshop indexers read that list rather than the description.

Include only compatibility details confirmed by project evidence: load-order requirements, conflicts, multiplayer behavior, and effects of adding or removing the mod from an existing save.

Answer the questions players ask most often, when the evidence supports an answer:

- Can it be added to an existing save, and does anything need doing afterwards, such as allowing new items in stockpile or bill filters?
- Can it be removed from an existing save, and what breaks if it is?
- For RimWorld, does it work with Combat Extended: patched in the mod, handled elsewhere, or not relevant because it does not touch combat?
- Does it work in multiplayer?

Leave a question out when its answer is unknown rather than guessing.

### Fork history

For a fork, name the original mod and author, explain why the fork exists, and describe the meaningful differences from the upstream mod. Omit this section for original mods.

### Credits and license

One heading. Put credits first, then the license as a short paragraph. Title it "License" when there are no credits.

Credit confirmed third-party contributors and upstream projects, preserving required license attribution. Omit self-credit for the page owner and credits for tools or vendors, including OpenAI. Keep production-tool provenance in internal artwork records rather than the public Workshop description.

For a fork, state that it inherits the original mod's license. Do not relicense it without authorization from the relevant copyright holders.

For an original mod, use its existing confirmed license. If no license can be confirmed, report the gap instead of inventing one.

For an original GPLv3 mod, state that commercial use is allowed and distributed modified versions must remain under GPLv3 with corresponding source available as required by the license. Do not claim GPLv3 unless the repository contains the official GPLv3 text or adding it is part of the request.

### AI disclosure

When the author profile named in the user's or project's agent instructions has an `ai-disclosure`, add its BBCode block immediately before Links, or last when Links is absent. Copy it verbatim. Omit the section when no profile is named or it has no disclosure. Never use a profile that was not named. This is an author disclosure, separate from tool credits and internal production records.

### Links

For mods the author owns or maintains, include these linked badges in the Links section. Replace `{repository-url}` with the confirmed project repository URL. If no repository URL is confirmed, omit the GitHub badge instead of adding a placeholder to `steam-description.md`.

Replace `{kofi-url}` with the `kofi-url` from the author profile named in the user's or project's agent instructions; when none is set, omit the Ko-fi badge.

Replace `{discord-url}` with the `discord-url` from the same profile; when none is set, omit the Discord badge.

Put the badges directly under the Links heading, with no introductory sentence.

[url={kofi-url}][img]https://img.shields.io/badge/Support_me_on_Ko--fi-72a4f2?style=for-the-badge&logo=kofi&logoColor=white[/img][/url]
[url={discord-url}][img]https://img.shields.io/badge/Discord-Join_the_server-5865F2?style=for-the-badge&logo=discord&logoColor=white[/img][/url]
[url={repository-url}][img]https://img.shields.io/badge/GitHub-Repository-181717?style=for-the-badge&logo=github&logoColor=white[/img][/url]

For a fork the author maintains, follow the badges with: `This does not imply endorsement by the original authors.` Inspect the inherited license and upstream project terms, and omit the Ko-fi badge when support links or monetization are explicitly prohibited. Keep upstream attribution clear.

Do not embed scripts or replace the badges with raw widget code.

When the project has a confirmed place for bug reports, such as GitHub Issues or a pinned Workshop discussion, link it here and say what to include. For RimWorld, ask for the game's `Player.log` file and the mod list or load order.

## Applicability

The opening, at least one topic section, and the license are required content. Settings, with its settings window image, is required when the mod has a settings window. Requirements and compatibility, and credits are conditional. Fork history is required only for forks. The status line is required for forks and for obsolete or discontinued mods. AI disclosure is included only when the author provides one. Links is conditional. Include it only when at least one confirmed and permitted link remains, and put all additional reference links there. Do not add empty sections or placeholder links.

## Update rules

Update an existing `steam-description.md` without discarding useful content. Preserve confirmed links, credits, compatibility notes, and formatting. Do not copy README or changelog text wholesale.

## Author voice and image text

Describe media positively and accurately, such as an illustrated motion preview. Omit stock disclaimers such as "it is not recorded gameplay" from public Workshop copy. Keep capture and verification notes in internal records; label illustrations accurately rather than claiming they are gameplay captures.

Write as the mod's owner. Use first person when describing personal work or decisions; describe the mod directly elsewhere. Omit third-person references to the owner's name and self-credit. Preserve required third-party attribution.

Make each section readable on its own, because players jump between sections. Name the thing instead of pointing to it with "below", "above" or "as mentioned earlier".

Keep headings to a short noun phrase of about 40 characters or fewer.

Use native Steam BBCode for section headings, group introductions and explanatory notes. When the page is illustrated, follow `workshop-page-guide.md` for image composition and preview checks.

## Public copy

Run the installed `unslop` skill on all reader-facing prose after drafting and before delivery. Preserve facts, names, identifiers, links, image URLs, and BBCode structure.

If `unslop` is unavailable, apply the rules in `writing-copy.md` manually and state in the delivery summary that `unslop` was unavailable.

Whichever route you take, also remove these patterns:

- Softeners: really, just, simply, actually, genuinely, honestly, truly.
- Exclamation marks and hype superlatives such as "best" or "ultimate".
- Emphasis crutches such as "Full stop" or "Let that sink in".
- A neat moral or summary line at the end of every section. Stop when the point is made.

Then score the draft from 1 to 10 for directness, rhythm, trust in the reader, sounding like a specific author, and density. Revise any draft that scores below 35 out of 50. Keep the score out of the description and the delivery summary.

## Validation

Confirm BBCode tags are balanced, Markdown formatting is absent, the description is within Steam's 8,000-character limit and contains no release notes, required content is present, the reader-first order is preserved, the page opens with the hook under no heading and the opening covers no more than the brief's messages, no heading reads "Description", "Features" or "How to use", every heading names a topic, no fact is repeated in a later section, each topic section says how to use its feature where the player has to act, a mod with a settings window shows it cropped to that window in the Settings section, dependencies follow the topic sections, a fork, obsolete, or discontinued mod opens with one status line above the opening, fork history explains both purpose and differences when applicable, Links is last, badge destinations use confirmed values, links are confirmed, compatibility and license claims match project evidence, and every behavior claim matches the mod's own in-game text, such as its inspect strings and setting tooltips. Headings use one capitalization style throughout, sentence case by default.

When a mod release version is available, confirm that exactly one Mod version line appears, in the version block before the first heading, its value matches the authoritative release metadata, and no placeholder remains. Confirm the Languages line lists every shipped language. Otherwise, confirm that the delivery reports the missing version evidence.

## Delivery

Write the result to `steam-description.md`. Return a concise summary and validation result. Do not reproduce the full description in chat unless requested.
