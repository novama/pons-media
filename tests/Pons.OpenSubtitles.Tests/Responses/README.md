# OpenSubtitles responses for the tests

Some were written by hand after the examples of the
[official OpenAPI document](https://opensubtitles.stoplight.io/api/v1/projects/opensubtitles/opensubtitles-api/nodes/open_api.json): the same fields and shapes,
made-up values. The ones marked "live" are real answers, recorded on 2026-12-08 (the key and the token travel in
headers and are not in the files; in `infos-user.json` the user id and name were replaced).

| File | Answer to |
| --- | --- |
| `login.json` | `POST /login`, free account |
| `login-vip.json` | `POST /login`, VIP account (`base_url` is `vip-api.opensubtitles.com`) |
| `subtitles-dracula.json` | `GET /subtitles` for Dracula (1931) in English and Spanish |
| `download.json` | `POST /download` |
| `quota-used-up.json` | `POST /download` once the daily quota is used up (status 406, as other clients report; not in the documentation) |
| `subtitles-dracula-live.json` | `GET /subtitles?languages=ea,en,es,sp&tmdb_id=138`, live |
| `infos-user.json` | `GET /infos/user`, VIP account, live |
| `infos-languages.json` | `GET /infos/languages`, live |
| `features-dracula-1931.json` | `GET /features?query=dracula&year=1931`, live |
| `features-breaking-bad-tvshow.json` | `GET /features?query=breaking bad&type=tvshow`, live |
| `logout.json` | `DELETE /logout`, live |
| `guessit-breaking-bad-s05e14.json` | `GET /utilities/guessit?filename=Breaking.Bad.S05E14.720p.HDTV.x264-EVOLVE.mkv`, live |
| `guessit-the-matrix-1999.json` | `GET /utilities/guessit?filename=the.matrix.1999.1080p.bluray.x264-group.mkv`, live |

The `ai-*.json` fixtures were authored on 2026-12-11 from the shapes in the
[official expanded v1.0.1 reference](https://ai.opensubtitles.com/api-docs). They are not live responses.
All names, identifiers, URLs and provider values in these fixtures are synthetic. The payment fixture's
`provider_defined` field deliberately tests lossless handling of an unspecified record schema, rather than
claiming an official payment field. The completed-job fixture adds synthetic future fields to test extension
data. Discovery tests reuse existing feature/subtitle recordings only to verify model decoding, not to claim
those bodies were recorded from discovery endpoints. See the [API coverage notes](../../../docs/opensubtitles-api.md).
