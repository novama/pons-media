# OMDb contract fixtures

The JSON files in this directory are synthetic responses derived from the OMDb parameter reference
and conventional Response/Error envelopes. They contain fictional titles, identifiers and ratings.
They are not recorded live responses and do not establish provider-wide compatibility.

References: [OMDb parameters](https://www.omdbapi.com/) and
[published Swagger document](https://www.omdbapi.com/swagger.json). The Swagger document supplies
request parameters but does not define response schemas. Error-envelope interpretation is tested
explicitly and unknown errors remain failures. No key or user data is present.

OMDb data remains subject to the provider's CC BY-NC 4.0 terms; the fixture contents here are synthetic.
