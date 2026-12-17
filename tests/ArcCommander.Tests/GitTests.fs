module GitTests

open Expecto
open System
open System.IO
open System.Runtime.InteropServices
open ArcCommander


let testGitisIgnored =
        // Regression test that both checks if an ignored large file and unignored large file equally does not recieve an individual LFS tracking rule.
        testCase "Git ignore rules are respected" (fun () ->
            let repoDir = Path.Combine(Path.GetTempPath(), $"arc-commander-git-ignore-{Guid.NewGuid():N}")
            Directory.CreateDirectory repoDir |> ignore
            try
                GitHelper.executeGitCommand repoDir "init"
                let ignoredPath = Path.Combine(repoDir, "assays", "someAssay", "dataset", "large.dat")
                let includedPath = Path.Combine(repoDir, "assays", "someAssay", "dataset", "included.dat")
                Directory.CreateDirectory(Path.GetDirectoryName ignoredPath) |> ignore
                File.WriteAllText(ignoredPath, "ignored")
                File.WriteAllText(includedPath, "included")
                File.WriteAllText(Path.Combine(repoDir, ".gitignore"), "assays/someAssay/dataset/large.dat\n")
                Expect.isTrue (GitHelper.isIgnored repoDir "assays/someAssay/dataset/large.dat") "Git should identify the ignored file"
                Expect.isFalse (GitHelper.isIgnored repoDir "assays/someAssay/dataset/included.dat") "Git should not identify the included file as ignored"
            finally
                Directory.Delete(repoDir, true)
        )

let testCredentialHostNormalization =
    testCase "Credential host normalization is platform independent" (fun () ->
        Expect.equal
            (GitHelper.normalizeCredentialHost "https://git.nfdi4plants.org/")
            "git.nfdi4plants.org"
            "A trailing slash should be removed"

        Expect.equal
            (GitHelper.normalizeCredentialHost "https://git.nfdi4plants.org")
            "git.nfdi4plants.org"
            "A host without a trailing slash should remain unchanged"

        Expect.equal
            (GitHelper.normalizeCredentialHost "https://git.nfdi4plants.org///")
            "git.nfdi4plants.org"
            "Multiple trailing slashes should be removed"
    )

let testCredentialHelperCommands =
    testCase "Credential helper commands are selected for each OS" (fun () ->
        Expect.equal
            (GitHelper.credentialHelperCommand OSPlatform.Windows)
            "credential approve"
            "Windows should use Git's standard credential helper"

        Expect.equal
            (GitHelper.credentialHelperCommand OSPlatform.OSX)
            "credential-osxkeychain store"
            "macOS should use the osxkeychain helper"

        Expect.equal
            (GitHelper.credentialHelperCommand OSPlatform.Linux)
            "credential approve"
            "Linux should use Git's standard credential helper"
    )

[<Tests>]
let gitTests = 
    testList "Git" [
        testGitisIgnored
        testCredentialHostNormalization
        testCredentialHelperCommands
    ]
