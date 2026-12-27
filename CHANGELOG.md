## [2.1.2](https://github.com/Bdaya-Dev/Bdaya.Abp.BackgroundJobs.PubSub/compare/v2.1.1...v2.1.2) (2026-12-27)

### Bug Fixes

* log an error when a running subscriber fails ([27fab69](https://github.com/Bdaya-Dev/Bdaya.Abp.BackgroundJobs.PubSub/commit/27fab6986dcda168197f23ea5c8059d523ad6c10))

## [2.1.1](https://github.com/Bdaya-Dev/Bdaya.Abp.BackgroundJobs.PubSub/compare/v2.1.0...v2.1.1) (2026-08-18)


### Bug Fixes

* consume the delayed topic, so delayed enqueues actually run ([45a6712](https://github.com/Bdaya-Dev/Bdaya.Abp.BackgroundJobs.PubSub/commit/45a6712958c57f2433e35fab561887bdde4866d0)), closes [invora-backend#312](https://github.com/invora-backend/issues/312)
* log when a delayed job's ScheduledTime is unparseable; guard the degrade ([3e702d7](https://github.com/Bdaya-Dev/Bdaya.Abp.BackgroundJobs.PubSub/commit/3e702d7136209690ff2c3698ff2c0fbb5c636a07))
* read an offset-less ScheduledTime as UTC; validate delayed backoffs ([b36292d](https://github.com/Bdaya-Dev/Bdaya.Abp.BackgroundJobs.PubSub/commit/b36292d62013ba9cd13338e552400a01b4d00409)), closes [#1](https://github.com/Bdaya-Dev/Bdaya.Abp.BackgroundJobs.PubSub/issues/1)

# [2.1.0](https://github.com/Bdaya-Dev/Bdaya.Abp.BackgroundJobs.PubSub/compare/v2.0.3...v2.1.0) (2026-03-14)


### Features

* **tests:** add end-to-end test for job handler execution path ([121065d](https://github.com/Bdaya-Dev/Bdaya.Abp.BackgroundJobs.PubSub/commit/121065dd1efd761122a4571ee837bd084d5f1e44))

## [2.0.3](https://github.com/Bdaya-Dev/Bdaya.Abp.BackgroundJobs.PubSub/compare/v2.0.2...v2.0.3) (2026-02-22)


### Bug Fixes

* **ci:** keep xUnit v3 apphost and build without --no-restore ([c38207b](https://github.com/Bdaya-Dev/Bdaya.Abp.BackgroundJobs.PubSub/commit/c38207b18fa3f0ccf5f7cd5d39bdd05bd76ecb4d))
* **tests:** ensure OutputType and UseAppHost are set for test project ([dc99b99](https://github.com/Bdaya-Dev/Bdaya.Abp.BackgroundJobs.PubSub/commit/dc99b993e798d343424cda528150edf7e44a4e00))

## [2.0.2](https://github.com/Bdaya-Dev/Bdaya.Abp.BackgroundJobs.PubSub/compare/v2.0.1...v2.0.2) (2026-02-22)


### Bug Fixes

* **ci:** pin .NET SDK via global.json for deterministic builds ([d1131a2](https://github.com/Bdaya-Dev/Bdaya.Abp.BackgroundJobs.PubSub/commit/d1131a25b3daf0a03653d439ac8e61599a057007))

## [2.0.1](https://github.com/Bdaya-Dev/Bdaya.Abp.BackgroundJobs.PubSub/compare/v2.0.0...v2.0.1) (2026-02-22)


### Bug Fixes

* **ci:** restore Release assets before no-restore build ([ceeac1d](https://github.com/Bdaya-Dev/Bdaya.Abp.BackgroundJobs.PubSub/commit/ceeac1d076c8907855e2fb72f58212e4ffe03a74))

# [2.0.0](https://github.com/Bdaya-Dev/Bdaya.Abp.BackgroundJobs.PubSub/compare/v1.1.0...v2.0.0) (2026-02-22)


* feat!: migrate BackgroundJobs PubSub to .NET 10 SDK, CPM, xUnit v3, and secure credential APIs ([98bc137](https://github.com/Bdaya-Dev/Bdaya.Abp.BackgroundJobs.PubSub/commit/98bc1375b7579924d024155ec7697be5bf54819f))


### BREAKING CHANGES

* This release migrates test infrastructure to xUnit v3 and updates credential configuration behavior to use explicit GoogleCredential assignment instead of deprecated path-based APIs. Build/CI now require .NET 10 SDK while libraries continue targeting net9.0.

# [1.1.0](https://github.com/Bdaya-Dev/Bdaya.Abp.BackgroundJobs.PubSub/compare/v1.0.0...v1.1.0) (2026-01-26)


### Features

* enhance authentication options in Pub/Sub configuration ([0f702e5](https://github.com/Bdaya-Dev/Bdaya.Abp.BackgroundJobs.PubSub/commit/0f702e5adfb4b160ac09d3cb804b6500afdcaf63))

# 1.0.0 (2026-01-26)


### Bug Fixes

* remove async from methods without await operators ([6ef24ec](https://github.com/Bdaya-Dev/Bdaya.Abp.BackgroundJobs.PubSub/commit/6ef24ec62ec3379955d0ba524aba2c82872f6e54))


### Features

* add semantic-release for automated versioning and publishing ([a69c71c](https://github.com/Bdaya-Dev/Bdaya.Abp.BackgroundJobs.PubSub/commit/a69c71cea93e75b58494782a928440b6bc86ef4b))
