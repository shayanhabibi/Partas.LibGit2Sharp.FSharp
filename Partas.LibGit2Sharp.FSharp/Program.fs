/// <summary>
/// Contains FSharp friendly wrappers of LibGit2Sharp functions
/// </summary>
module LibGit2Sharp.FSharp

open System
open LibGit2Sharp

[<RequireQualifiedAccess>]
module Repository =
    /// <summary>
    /// Initialize a repository at the specified <paramref name="path"/>.
    /// </summary>
    /// <param name="path">The path to the working folder when initializing a standard ".git" repository. Otherwise, when initializing a bare repository, the path to the expected location of this later.</param>
    /// <returns>The repository.</returns>
    let inline load path = new Repository(path)
    /// <summary>
    /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
    /// </summary>
    let dispose: Repository -> unit = _.Dispose()
    let commits: Repository -> IQueryableCommitLog = _.Commits
    let branches: Repository -> BranchCollection = _.Branches
    let config: Repository -> Configuration = _.Config
    let diff: Repository -> Diff = _.Diff
    let head: Repository -> Branch = _.Head
    let index: Repository -> Index = _.Index
    let database: Repository -> ObjectDatabase = _.ObjectDatabase
    let tags: Repository -> TagCollection = _.Tags
    let worktrees: Repository -> WorktreeCollection = _.Worktrees
    let ignores: Repository -> Ignore = _.Ignore
    let info: Repository -> RepositoryInformation = _.Info
    let network: Repository -> Network = _.Network
    let notes: Repository -> NoteCollection = _.Notes
    let rebase: Repository -> Rebase = _.Rebase
    let refs: Repository -> ReferenceCollection = _.Refs
    let stashes: Repository -> StashCollection = _.Stashes
    let submodules: Repository -> SubmoduleCollection = _.Submodules

    let checkout options paths tree (repository: Repository) =
        repository.Checkout(tree, paths, options)

    let applyTag tagName : Repository -> _ = _.ApplyTag(tagName)

    let lookup lookupString : Repository -> _ =
        _.Lookup(lookupString: string) >> ValueOption.ofObj

    let isValid: string -> bool = Repository.IsValid
    let discover: string -> string = Repository.Discover

    /// <remarks>
    /// Returns <c>ValueNone</c> if no annotated tag describing the commit
    /// is found.
    /// </remarks>
    /// <summary>
    /// Finds the most recent annotated tag that is reachable from a commit.
    /// If the tag points to the commit, then only the tag is shown. Otherwise, it suffixes the tag name with the number of additional commits on top of the tagged object and the abbreviated object name of the most recent commit.
    /// </summary>
    let describe commit (repository: Repository) =
        try
            repository.Describe(commit) |> ValueSome
        with e ->
            ValueNone

[<RequireQualifiedAccess>]
module ObjectDatabase =
    let calculateHistoryDivergence commit1 commit2 : ObjectDatabase -> _ =
        _.CalculateHistoryDivergence(commit1, commit2)

    let retrieveMetadata object : ObjectDatabase -> GitObjectMetadata = _.RetrieveObjectMetadata(object)
    let shortenId object : ObjectDatabase -> string = _.ShortenObjectId(object)

[<RequireQualifiedAccess>]
module RepositoryInformation =
    let message: RepositoryInformation -> string voption =
        _.Message >> ValueOption.ofObj

    let path: RepositoryInformation -> string = _.Path
    let currentOperation: RepositoryInformation -> CurrentOperation = _.CurrentOperation
    let isBare: RepositoryInformation -> bool = _.IsBare
    let isHeadDetached: RepositoryInformation -> bool = _.IsHeadDetached
    let isHeadUnborn: RepositoryInformation -> bool = _.IsHeadUnborn
    let isShallow: RepositoryInformation -> bool = _.IsShallow
    /// <summary>
    /// Working Directory can return <c>null</c> if the repo is a <c>bare</c> repo. Use
    /// this when you are sure this is not the case.
    /// </summary>
    let workingDirectory: RepositoryInformation -> string = _.WorkingDirectory

    let tryWorkingDirectory: RepositoryInformation -> string voption =
        _.WorkingDirectory >> ValueOption.ofObj

[<RequireQualifiedAccess>]
module Commit =
    let message: Commit -> string = _.Message
    /// <summary>
    /// Alias for <c>MessageShort</c>
    /// </summary>
    let subject: Commit -> string = _.MessageShort
    let messageShort = subject
    /// <summary>
    /// Is lazy loaded, and can throw an exception if the commit no longer exists.
    /// </summary>
    let parents: Commit -> seq<Commit> = _.Parents

    /// <summary>
    /// Prevents exceptions if the commit does not exist anymore.
    /// </summary>
    let tryParents (commit: Commit) : seq<Commit> voption =
        try
            commit.Parents |> ValueOption.ofObj
        with e ->
            ValueNone

    let author: Commit -> Signature = _.Author
    let committer: Commit -> Signature = _.Committer
    let encoding: Commit -> string = _.Encoding
    let isMissing: Commit -> bool = _.IsMissing
    let notes: Commit -> seq<Note> = _.Notes

    let prettifyMessage: Commit -> string =
        message >> fun msg -> Commit.PrettifyMessage(msg, '#')

    let sha: Commit -> string = _.Sha
    let tree: Commit -> Tree = _.Tree
    let id: Commit -> ObjectId = _.Id
    let getTreeItem path : Commit -> _ = _.Item(path)
    let tryGetTreeItem path : Commit -> _ = _.Item(path) >> ValueOption.ofObj

[<RequireQualifiedAccess>]
module Branch =
    let commits: Branch -> ICommitLog = _.Commits
    let fullName: Branch -> string = _.CanonicalName
    let name: Branch -> string = _.FriendlyName
    let isHead: Branch -> bool = _.IsCurrentRepositoryHead
    let isRemote: Branch -> bool = _.IsRemote
    let isTracking: Branch -> bool = _.IsTracking
    let getTreeItem (path: string) : Branch -> _ = _.Item(path) >> ValueOption.ofObj
    let ref: Branch -> Reference = _.Reference
    let tip: Branch -> Commit = _.Tip

    let remoteName (branch: Branch) =
        if isRemote branch then
            ValueSome branch.RemoteName
        else
            ValueNone

    let trackedBranch: Branch -> Branch voption = _.TrackedBranch >> ValueOption.ofObj
    let trackingDetails: Branch -> BranchTrackingDetails = _.TrackingDetails
    let upstreamBranchFullName: Branch -> string = _.UpstreamBranchCanonicalName

[<RequireQualifiedAccess>]
module ICommitLog =
    let sortedBy: ICommitLog -> CommitSortStrategies = _.SortedBy

[<RequireQualifiedAccess>]
module BranchTrackingDetails =
    let aheadBy: BranchTrackingDetails -> int voption =
        _.AheadBy >> ValueOption.ofNullable

    let behindBy: BranchTrackingDetails -> int voption =
        _.BehindBy >> ValueOption.ofNullable

    let commonAncestor: BranchTrackingDetails -> Commit voption =
        _.CommonAncestor >> ValueOption.ofObj

[<RequireQualifiedAccess>]
module Tag =
    let fullName: Tag -> string = _.CanonicalName
    let name: Tag -> string = _.FriendlyName
    let ref: Tag -> Reference = _.Reference
    let isAnnotated: Tag -> bool = _.IsAnnotated
    let annotation: Tag -> TagAnnotation voption = _.Annotation >> ValueOption.ofObj
    let peeled: Tag -> GitObject = _.PeeledTarget
    let target: Tag -> GitObject = _.Target

[<RequireQualifiedAccess>]
module TagAnnotation =
    let message: TagAnnotation -> string = _.Message
    let isMissing: TagAnnotation -> bool = _.IsMissing
    let sha: TagAnnotation -> string = _.Sha
    let id: TagAnnotation -> ObjectId = _.Id
    let name: TagAnnotation -> string = _.Name
    let target: TagAnnotation -> GitObject = _.Target
    let tagger: TagAnnotation -> Signature = _.Tagger

    let tryPeel<'T when 'T :> GitObject> (tag: TagAnnotation) =
        try
            tag.Peel<'T>() |> ValueSome
        with e ->
            ValueNone

    let peel<'T when 'T :> GitObject> : TagAnnotation -> 'T = _.Peel<'T>()

[<RequireQualifiedAccess>]
module Signature =
    let name: Signature -> string = _.Name
    let email: Signature -> string = _.Email
    let date: Signature -> DateTimeOffset = _.When

[<RequireQualifiedAccess>]
module Reference =
    let fullName: Reference -> string = _.CanonicalName
    let isLocalBranch: Reference -> bool = _.IsLocalBranch
    let isNote: Reference -> bool = _.IsNote
    let isRemoteTrackingBranch: Reference -> bool = _.IsRemoteTrackingBranch
    let isTag: Reference -> bool = _.IsTag
    let targetIdentifier: Reference -> string = _.TargetIdentifier
    let resolve: Reference -> DirectReference = _.ResolveToDirectReference()

module DirectReference = Reference

[<RequireQualifiedAccess>]
module Tree =
    let tryGet path : Tree -> _ = _.Item(path) >> ValueOption.ofObj
    let get path : Tree -> _ = _.Item(path)
    let sha: Tree -> string = _.Sha
    let count: Tree -> int = _.Count
    let isMissing: Tree -> bool = _.IsMissing

    let enumerate: Tree -> System.Collections.Generic.IEnumerator<TreeEntry> =
        _.GetEnumerator()

    let id: Tree -> ObjectId = _.Id

[<RequireQualifiedAccess>]
module TreeEntry =
    let mode: TreeEntry -> Mode = _.Mode
    let name: TreeEntry -> string = _.Name
    let path: TreeEntry -> string = _.Path
    let target: TreeEntry -> GitObject = _.Target
    let targetType: TreeEntry -> TreeEntryTargetType = _.TargetType

    let targetIsBlob: TreeEntry -> bool =
        targetType >> _.HasFlag(TreeEntryTargetType.Blob)

    let targetIsTree: TreeEntry -> bool =
        targetType >> _.HasFlag(TreeEntryTargetType.Tree)

    let targetIsLink: TreeEntry -> bool =
        targetType >> _.HasFlag(TreeEntryTargetType.GitLink)

    let targetAsBlob: TreeEntry -> Blob = target >> _.Peel<Blob>()
    let targetAsTree: TreeEntry -> Tree = target >> _.Peel<Tree>()
    let targetAsLink: TreeEntry -> GitLink = target >> _.Peel<GitLink>()

[<RequireQualifiedAccess>]
module Blob =
    let isMissing: Blob -> bool = _.IsMissing
    let sha: Blob -> string = _.Sha
    let id: Blob -> ObjectId = _.Id

    /// <summary>
    /// Wraps the operation with a <c>try ... with</c>
    /// </summary>
    let tryIsBinary (blob: Blob) : bool voption =
        try
            blob.IsBinary |> ValueSome
        with e ->
            ValueNone

    let isBinary: Blob -> bool = _.IsBinary

    /// <summary>
    /// Wraps the operation with a <c>try ... with</c>
    /// </summary>
    let trySize (blob: Blob) : int64 voption =
        try
            blob.Size |> ValueSome
        with e ->
            ValueNone

    let size: Blob -> int64 = _.Size

    let tryPeel<'T when 'T :> GitObject> (blob: Blob) =
        try
            blob.Peel<'T>() |> ValueSome
        with e ->
            ValueNone

    let peel<'T when 'T :> GitObject> : Blob -> 'T = _.Peel<'T>()
    let contentStream filteringOptions : Blob -> _ = _.GetContentStream(filteringOptions)

    let tryContentStream filteringOptions blob =
        try
            contentStream filteringOptions blob |> ValueSome
        with _ ->
            ValueNone

    let contentText: Blob -> string = _.GetContentText()

    let tryContentText blob : string voption =
        try
            contentText blob |> ValueSome
        with _ ->
            ValueNone

[<RequireQualifiedAccess>]
module GitLink =
    let isMissing: GitLink -> bool = _.IsMissing
    let sha: GitLink -> string = _.Sha
    let id: GitLink -> ObjectId = _.Id
    let peel<'T when 'T :> GitObject> : GitLink -> 'T = _.Peel<'T>()

    let tryPeel<'T when 'T :> GitObject> gitLink =
        try
            peel<'T> gitLink |> ValueSome
        with _ ->
            ValueNone

[<RequireQualifiedAccess>]
module Note =
    let message: Note -> string = _.Message
    let blobId: Note -> ObjectId = _.BlobId
    let gitNamespace: Note -> _ = _.Namespace
    let targetId: Note -> ObjectId = _.TargetObjectId

[<RequireQualifiedAccess>]
module ObjectId =
    let sha: ObjectId -> _ = _.Sha
    let rawId: ObjectId -> _ = _.RawId

[<RequireQualifiedAccess>]
module GitObject =
    let sha: GitObject -> string = _.Sha
    let isMissing: GitObject -> bool = _.IsMissing
    let id: GitObject -> ObjectId = _.Id
    let peel<'T when 'T :> GitObject> : GitObject -> 'T = _.Peel<'T>()

    let tryPeel<'T when 'T :> GitObject> gitObj =
        try
            peel<'T> gitObj |> ValueSome
        with _ ->
            ValueNone

[<RequireQualifiedAccess>]
module Index =
    let get (path: string) : Index -> _ = _.Item(path)
    let tryGet path = get path >> ValueOption.ofObj
    let count: Index -> int = _.Count
    let conflicts: Index -> ConflictCollection = _.Conflicts
    let isFullyMerged: Index -> bool = _.IsFullyMerged
    let addFile path : Index -> _ = _.Add(path: string)
    let addBlob mode path blob : Index -> _ = _.Add(blob, path, mode)

    let enumerate: Index -> System.Collections.Generic.IEnumerator<IndexEntry> =
        _.GetEnumerator()

    let clear: Index -> unit = _.Clear()
    let remove path : Index -> _ = _.Remove(path)
    let replaceWithCommit (commit: Commit) : Index -> _ = _.Replace(commit)
    let replaceWithTree (tree: Tree) : Index -> _ = _.Replace(tree)
    let replaceWithCommitPaths paths commit : Index -> _ = _.Replace(commit, paths)
    let replace options paths commit : Index -> _ = _.Replace(commit, paths, options)
    let write: Index -> unit = _.Write()
    let writeToTree: Index -> Tree = _.WriteToTree()

[<RequireQualifiedAccess>]
module Ignore =
    let addTemporaryRules rules : Ignore -> _ = _.AddTemporaryRules(rules)
    let isPathIgnore path : Ignore -> _ = _.IsPathIgnored(path)
    let resetTemporaryRules: Ignore -> unit = _.ResetAllTemporaryRules()

[<RequireQualifiedAccess>]
module Mode =
    let isField: Mode -> bool = _.HasFlag(Mode.GitLink)
    let isDirectory: Mode -> bool = _.HasFlag(Mode.Directory)
    let isExecutableFile: Mode -> bool = _.HasFlag(Mode.ExecutableFile)
    let isNonExecutableFile: Mode -> bool = _.HasFlag(Mode.NonExecutableFile)

    let isNonExecutableGroupWritableFile: Mode -> bool =
        _.HasFlag(Mode.NonExecutableGroupWritableFile)

    let isNonexistent: Mode -> bool = _.HasFlag(Mode.Nonexistent)
    let isSymbolicLink: Mode -> bool = _.HasFlag(Mode.SymbolicLink)

[<RequireQualifiedAccess>]
module Network =
    let remotes: Network -> RemoteCollection = _.Remotes

    let listRefsForUrl url : Network -> _ =
        _.ListReferences(url: string) >> ValueOption.ofObj

    let listRefsForRemote remote : Network -> _ =
        _.ListReferences(remote: Remote) >> ValueOption.ofObj

    let fetch refSpecs path : Network -> _ = _.Fetch(path, refSpecs)

    let pushBranch branch (network: Network) =
        try
            network.Push(branch: Branch) |> Ok
        with :? LibGit2SharpException as e ->
            Error e

    let pushBranches branches (network: Network) =
        try
            network.Push(branches: Branch seq) |> Ok
        with :? LibGit2SharpException as e ->
            Error e

    let pushBranchWith (options: PushOptions) (branch: Branch) (network: Network) =
        try
            network.Push(branch, options) |> Ok
        with :? LibGit2SharpException as e ->
            Error e

type CommitFilter with
    static member init = CommitFilter()

[<RequireQualifiedAccess>]
module CommitFilter =
    module Get =
        let excludeReachableFrom: CommitFilter -> _ =
            _.ExcludeReachableFrom >> ValueOption.ofObj >> unbox<GitObject voption>

        let since: CommitFilter -> _ = excludeReachableFrom

        let includeReachableFrom: CommitFilter -> _ =
            _.IncludeReachableFrom >> ValueOption.ofObj >> unbox<GitObject voption>

        let until: CommitFilter -> _ = includeReachableFrom
        let firstParentOnly: CommitFilter -> _ = _.FirstParentOnly
        let sortBy (filter: CommitFilter) = filter.SortBy

    let excludeReachableFrom value (filter: CommitFilter) =
        filter.ExcludeReachableFrom <- value
        filter

    let includeReachableFrom value (filter: CommitFilter) =
        filter.IncludeReachableFrom <- value
        filter

    /// Alias for <c>excludeReachableFrom</c>
    let since = excludeReachableFrom
    /// Alias for <c>includeReachableFrom</c>
    let until = includeReachableFrom

    let firstParentOnly (filter: CommitFilter) =
        filter.FirstParentOnly <- true
        filter

    let sortBy sortStrategy (filter: CommitFilter) =
        filter.SortBy <- sortStrategy
        filter

    /// <summary>
    /// Initialises a commit filter for common patterns
    /// </summary>
    module Common =
        let between since until =
            CommitFilter.init |> excludeReachableFrom since |> includeReachableFrom until

        let until until =
            CommitFilter.init |> includeReachableFrom until

        let since since =
            CommitFilter.init |> excludeReachableFrom since

[<RequireQualifiedAccess>]
module CommitLog =
    let sortedBy: CommitLog -> _ = _.SortedBy
    let enumerate: CommitLog -> _ = _.GetEnumerator()
    let queryBy filter : #IQueryableCommitLog -> _ = _.QueryBy(filter: CommitFilter)
    let queryByPath path : #IQueryableCommitLog -> _ = _.QueryBy(path: string)
    let queryByPathWith filter path : #IQueryableCommitLog -> _ = _.QueryBy(path, filter)

    module Query =
        let between since until =
            CommitFilter.Common.between since until |> queryBy

        let until until =
            CommitFilter.Common.until until |> queryBy

        let since since =
            CommitFilter.Common.since since |> queryBy

[<RequireQualifiedAccess>]
module LogEntry =
    let path: LogEntry -> _ = _.Path
    let commit: LogEntry -> _ = _.Commit

[<RequireQualifiedAccess>]
module CommitSortStrategies =
    let inline private has flag : CommitSortStrategies -> bool = _.HasFlag(flag)
    let isNone: CommitSortStrategies -> bool = has CommitSortStrategies.None
    let hasTime: CommitSortStrategies -> bool = has CommitSortStrategies.Time

    let hasTopological: CommitSortStrategies -> bool =
        has CommitSortStrategies.Topological

    let hasReverse: CommitSortStrategies -> bool = has CommitSortStrategies.Reverse

type DescribeOptions with
    static member init = DescribeOptions()

[<RequireQualifiedAccess>]
module DescribeOptions =
    let alwaysRenderLongFormat options =
        (options: DescribeOptions).AlwaysRenderLongFormat <- true

    let neverRenderLongFormat options =
        (options: DescribeOptions).AlwaysRenderLongFormat <- false

    let minCommitIdAbbrevLen length options =
        (options: DescribeOptions).MinimumCommitIdAbbreviatedSize <- length

    let onlyFirstParent options =
        (options: DescribeOptions).OnlyFollowFirstParent <- true

    let followParents options =
        (options: DescribeOptions).OnlyFollowFirstParent <- false

    let commitIdFallback options =
        (options: DescribeOptions).UseCommitIdAsFallback <- true

    let noCommitIdFallback options =
        (options: DescribeOptions).UseCommitIdAsFallback <- false

    let strategy strategy options =
        (options: DescribeOptions).Strategy <- strategy

[<RequireQualifiedAccess>]
module HistoryDivergence =
    let aheadBy: HistoryDivergence -> int voption = _.AheadBy >> ValueOption.ofNullable

    let behindBy: HistoryDivergence -> int voption =
        _.BehindBy >> ValueOption.ofNullable

    let one: HistoryDivergence -> Commit voption = _.One >> ValueOption.ofObj
    let another: HistoryDivergence -> Commit voption = _.Another >> ValueOption.ofObj

    let commonAncestor: HistoryDivergence -> Commit voption =
        _.CommonAncestor >> ValueOption.ofObj

[<RequireQualifiedAccess>]
module Worktree =
    let name: Worktree -> string = _.Name
    let isLocked: Worktree -> bool = _.IsLocked
    let lockReason: Worktree -> string = _.LockReason
    let repository: Worktree -> Repository = _.WorktreeRepository
    let lock reason : Worktree -> _ = _.Lock(reason)
    let unlock: Worktree -> unit = _.Unlock()

[<RequireQualifiedAccess>]
module TreeChanges =
    let count: TreeChanges -> int = _.Count
    let added: TreeChanges -> seq<TreeEntryChanges> = _.Added
    let conflicted: TreeChanges -> seq<TreeEntryChanges> = _.Conflicted
    let copied: TreeChanges -> seq<TreeEntryChanges> = _.Copied
    let deleted: TreeChanges -> seq<TreeEntryChanges> = _.Deleted
    let modified: TreeChanges -> seq<TreeEntryChanges> = _.Modified
    let renamed: TreeChanges -> seq<TreeEntryChanges> = _.Renamed
    let typeChanged: TreeChanges -> seq<TreeEntryChanges> = _.TypeChanged
    let unmodified: TreeChanges -> seq<TreeEntryChanges> = _.Unmodified

    let enumerate: TreeChanges -> System.Collections.Generic.IEnumerator<TreeEntryChanges> =
        _.GetEnumerator()

    let dispose: TreeChanges -> unit = _.Dispose()

[<RequireQualifiedAccess>]
module Remote =
    let isAutomaticallyPruneOnFetch: Remote -> bool = _.AutomaticallyPruneOnFetch
    let fetchRefSpecs: Remote -> seq<RefSpec> = _.FetchRefSpecs
    let name: Remote -> string = _.Name
    let pushRefSpecs: Remote -> seq<RefSpec> = _.PushRefSpecs
    let pushUrl: Remote -> string = _.PushUrl
    let tagFetchMode: Remote -> TagFetchMode = _.TagFetchMode
    let url: Remote -> string = _.Url
    let dispose: Remote -> unit = _.Dispose()
    let isValidName = Remote.IsValidName

[<RequireQualifiedAccess>]
module GitObjectMetadata =
    let typ: GitObjectMetadata -> ObjectType = _.Type
    let size: GitObjectMetadata -> int64 = _.Size
    let isCommit: GitObjectMetadata -> bool = typ >> _.HasFlag(ObjectType.Commit)
    let isBlob: GitObjectMetadata -> bool = typ >> _.HasFlag(ObjectType.Blob)
    let isTree: GitObjectMetadata -> bool = typ >> _.HasFlag(ObjectType.Tree)
    let isTag: GitObjectMetadata -> bool = typ >> _.HasFlag(ObjectType.Tag)

    let getFlags (o: GitObjectMetadata) =
        [
            if isCommit o then
                ObjectType.Commit
            if isBlob o then
                ObjectType.Blob
            if isTree o then
                ObjectType.Tree
            if isTag o then
                ObjectType.Tag
        ]

/// <summary>
/// Note that the <c>Diff</c> methods are numerous and accept different types.<br/>
/// You can expect just a few common comparisons and helpers here.
/// </summary>
[<RequireQualifiedAccess>]
module Diff =
    let inline private get func : Diff -> 'T = func

    module Tree =
        let compare<'ChangeType when 'ChangeType: not struct and 'ChangeType :> IDiffResult> (old: Tree) (newTree: Tree) =
            get _.Compare<'ChangeType>(old, newTree)

        let compareWith<'ChangeType when 'ChangeType: not struct and 'ChangeType :> IDiffResult>
            (options: CompareOptions)
            (old: Tree)
            (newTree: Tree)
            =
            get _.Compare<'ChangeType>(old, newTree, options)

    module Commit =
        let compare<'ChangeType when 'ChangeType: not struct and 'ChangeType :> IDiffResult> (old: Commit) (newCommit: Commit) =
            get _.Compare<'ChangeType>(old.Tree, newCommit.Tree)

        let compareWith<'ChangeType when 'ChangeType: not struct and 'ChangeType :> IDiffResult>
            (options: CompareOptions)
            (old: Commit)
            (newCommit: Commit)
            =
            get _.Compare<'ChangeType>(old.Tree, newCommit.Tree, options)

[<RequireQualifiedAccess>]
module TreeEntryChanges =
    let exists: TreeEntryChanges -> bool = _.Exists
    let mode: TreeEntryChanges -> Mode = _.Mode
    let oid: TreeEntryChanges -> ObjectId = _.Oid
    let path: TreeEntryChanges -> string = _.Path
    let status: TreeEntryChanges -> ChangeKind = _.Status
    let oldExists: TreeEntryChanges -> bool = _.OldExists
    let oldMode: TreeEntryChanges -> Mode = _.OldMode
    let oldOid: TreeEntryChanges -> ObjectId = _.OldOid
    let oldPath: TreeEntryChanges -> string = _.OldPath
