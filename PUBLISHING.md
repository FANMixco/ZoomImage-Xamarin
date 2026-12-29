# Publishing ZoomImage-Xamarin

The workflow in .github/workflows/nuget.yml builds the package and Android sample
on pull requests, pushes to master, manual runs and published GitHub releases.
Only published releases in FANMixco/ZoomImage-Xamarin can enter the publish job.
That job downloads the checked package from the same run and uses NuGet/login
with GitHub OIDC. No permanent NuGet API key is required.

## One-time setup

1. Configure the GitHub environment named `nuget`. Restrict deployment tags to
   `v*` and configure reviewers if the repository supports them. Protect release
   tags and workflow changes, since the release runs code from the tagged commit.
2. Sign in to nuget.org as `fanmixco`. Under Trusted Publishing, authorize
   repository owner `FANMixco`, repository `ZoomImage-Xamarin`, workflow file
   `nuget.yml` and environment `nuget`. Limit the policy to new versions of
   `ZoomImage-Xamarin` where available.
3. Run the workflow manually to inspect the package artifact before releasing.
   A manual run does not request publishing credentials.

See [NuGet Trusted Publishing](https://learn.microsoft.com/nuget/nuget-org/trusted-publishing).

## Release checklist

1. For a Java update, run the Zoomage tests and release build, update the bundled
   AAR as described in README.md, and review the Java and C# API changes together.
   The workflow builds from the checked-in AAR, never from a moving branch.
2. Set ZoomImageVersion in Directory.Build.props to a new NuGet version.
   Review the sample on a device and merge the verified changes.
3. Publish a GitHub release on that commit with the exact tag v followed by the
   package version. For example, mark `v1.4.0-preview.1` as a prerelease.
   Creating a tag alone does not publish. Approve the environment if required.
4. Check the publish job and the package on NuGet.org. Published versions are
   immutable. Use a new version for corrections.
