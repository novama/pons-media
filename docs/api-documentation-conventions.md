# API documentation conventions

These conventions apply to every `docs/*-api.md` page. API notes describe the provider contract, the
operations exposed by its Pons client and the behavior consumers need to understand. Package READMEs contain
installation, configuration and usage examples. Fixture provenance belongs in the corresponding
test-fixture README. Transient test results belong in CI logs or local artifacts.

The introduction, metadata table and official-reference list are generated from
`metadata/api-clients.json`, which also generates each package's local `ClientInfo.About` declaration.
Update that file and run `scripts/Update-ApiMetadata.ps1`; do not edit marked generated blocks directly.
Use `scripts/Update-ApiMetadata.ps1 -Check` to detect drift. Normal provider tests also check compiled
metadata and generated documentation against the canonical file. See [local About metadata](local-about.md).

## Title, introduction and metadata

Use `# <Service> API notes`, with the provider's usual product name. Keep version numbers in the metadata
rather than the title. Keep the existing lowercase `<provider>-api.md` file name.

Follow the title with one or two provider-specific sentences describing the client's main capabilities
and, when useful, an important scope or usage constraint. Avoid a generic sentence that merely announces
that the page describes an API. The scope section can then explain the supported operations in detail.

Use a compact, ordinary metadata table immediately after the introduction:

| Item | Content |
| --- | --- |
| API | The provider's API identifier/version, or its API name/path when no separate version is established |
| Base path | The API root path, when established; this is not a configured connection address |
| Documentation | The documentation/specification version when available; identify rolling references briefly |
| Pinned release | The application release when it pins the contract, distinct from the API/specification version |
| Last checked | One ISO date (`YYYY-MM-DD`) for the latest actual reference check |
| Capability groups | Curated library capability identifiers, distinct from server permissions and full endpoint coverage |

Omit unavailable or irrelevant rows rather than inventing versions or adding placeholder text. Preserve the
scope of the reference check: a version-label check does not establish a full contract review or live
compatibility. Formatting changes do not advance its date. Keep source links in References, not in the
metadata table. Do not add earlier review dates, run histories, server inventories or test counts here.

Reference metadata is regular page content, so do not put it in a Note. Reserve notices for useful asides
that require attention. When a notice genuinely needs multiple paragraphs, separate them with blank quoted
lines (`>`); consecutive quoted source lines alone form one Markdown paragraph.

```markdown
# OpenSubtitles API notes

`Pons.OpenSubtitles` searches subtitle catalogs, requests download conversions and manages explicit
AI translation, transcription and language-detection jobs. AI job submissions require account credits.

| Item | Value |
| --- | --- |
| API | REST v1 |
| Documentation | v1.0.1 (rolling) |
| Last checked | 2026-12-11 |

## Scope and coverage

Describe the implemented operations and exclusions here, followed by the other applicable sections.

## References

### Official documentation

- [OpenAPI document](https://opensubtitles.stoplight.io/api/v1/projects/opensubtitles/opensubtitles-api/nodes/open_api.json)
- [Expanded API reference](https://ai.opensubtitles.com/api-docs)

### Community references

- [API discussion](https://forum.opensubtitles.com/t/does-the-client-need-to-wait-after-a-successful-login/2247)
```

## References and citations

Maintain one consolidated References section near the bottom of each page. Group the source inventory
in this order, omitting categories that have no useful entries:

- **Official documentation:** provider specifications, API references and help articles.
- **Upstream implementation:** provider implementation code, pinned to the reference release where possible.
- **Community references:** supplementary discussions or third-party references.

Use these names as third-level headings. Give each distinct source one entry in the inventory, with a
descriptive link label. Prefer release-pinned specifications or code when available. A provider's OpenAPI
document is official documentation even when hosted in its source repository.

Do not repeat the source inventory in a top note or introductory bullet list. Keep focused citations beside
the facts they support when a reader needs the exact endpoint, controller or discussion. Such citations may
also appear in References, but avoid repeating general landing-page links without a distinct purpose.
Evidence-label definitions belong in these conventions, not in a legend repeated on every API page.

## Section order

Use these second-level headings in order where applicable; omit a section when it has no useful content:

1. **Scope and coverage:** the implemented subset, read/write scope, endpoint-to-method mappings and exclusions.
2. **Authentication:** base addresses, credentials, caller headers and session behavior.
3. **Operations:** endpoint parameters, responses and provider-specific workflows.
4. **Models and pagination:** response representations, identifiers, filters, page rules and enumeration.
5. **Errors and limits:** status handling, exceptions, quotas, retries, cancellation and deadlines.
6. **Compatibility and limitations:** version requirements, conflicting or incomplete contracts and known coverage gaps.
7. **References:** the consolidated, categorized source inventory.

Use third-level headings for provider-specific topics, including attribution requirements. Keep these topics
near the behavior they explain. A source column in a behavior table is named **Evidence**; operation tables
may use columns appropriate to their endpoint/method mapping.

## Evidence

Use these labels consistently in tables and prose, adding a direct supporting link where useful:

| Label | Meaning |
| --- | --- |
| Official | Documented by the provider in a specification, reference or help article |
| Source | Established by the provider's implementation code |
| Community | Reported in a discussion or third-party reference |
| Client | Implemented by Pons; an upstream guarantee is not implied |
| Observed | Seen in an actual server response or recorded response; an upstream guarantee is not implied |
| Unconfirmed | Unknown, conflicting or insufficiently supported; describe the practical limitation explicitly |

Use multiple labels when a fact has more than one basis. Authored contract fixtures and offline tests verify
client handling; they do not establish observed server compatibility. Identify disagreements locally and
explain which behavior the client follows. Do not silently promote a community report or an observation into
an official contract.

## Maintenance

Keep relevant observed behavior and concise compatibility limitations in the API page. Document fixture
sources, authored versus recorded status and sanitization in the fixture README; update that information
when fixtures change. Link to it when it provides useful context.

Use CI logs or local artifacts for individual run dates, server/environment details, request counts,
pass/fail/skip totals and execution narratives. Do not maintain a separate validation report or duplicate
these details across documentation. Successful empty responses do not establish populated model shapes;
keep such limitations explicit without reproducing a run history.

Write in present tense with concrete provider and client names. Avoid phrases such as "what the API did when
it was called," references to how the documentation was rendered, and chronological review diaries. Do not
repeat generic disclaimers in every section or add empty boilerplate to force symmetry.

Before finishing an update, check all API pages for consistent headings, metadata fields, grouped references,
reference dates and local links. Update links when headings move. Preserve technical facts and qualifications;
a documentation cleanup is not a new reference review, live check or expansion of API coverage.

## Style guidance

This is a repository convention, not a claim of compliance with an international prose-documentation standard.
It follows practical guidance from:

- [Diátaxis reference guidance](https://diataxis.fr/reference/): concise, factual descriptions with predictable organization.
- [Google's linking guidance](https://developers.google.com/style/cross-references): descriptive, relevant links without unnecessary repetition.
- [Google's notice guidance](https://developers.google.com/style/notices): use notices selectively, rather than for routine references.
