using LarkSuite.OapiModels;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Trivial.Net;
using Trivial.Text;

namespace LarkSuite;

public partial class LarkApi
{
    private readonly Dictionary<string, List<Action<LarkEventMessageArgs>>> handlers = [];

    /// <summary>
    /// Sends a chat message.
    /// </summary>
    /// <param name="options">The options.</param>
    /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The sending response.</returns>
    public Task<LarkResponseBody<LarkMessageResponse>> SendMessageAsync(LarkMessageRequest options, CancellationToken cancellationToken = default)
        => PostAsync<LarkMessageResponse>(LarkUrls.ToUrl(LarkUrls.SendMessage, options), JsonObjectNode.ConvertFrom(options), cancellationToken);

    /// <summary>
    /// Sends a chat message.
    /// </summary>
    /// <param name="options">The options.</param>
    /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The sending response.</returns>
    public Task<LarkResponseBody<LarkMessageResponse>> SendMessageAsync(LarkMessageStreamingRequest? options, CancellationToken cancellationToken = default)
        => options?.Request is null ? Task.FromResult(new LarkResponseBody<LarkMessageResponse>(true, "Requires options but empty.")) : SendMessageAsync(options.Request, cancellationToken);

    /// <summary>
    /// Gets a specific chat message.
    /// </summary>
    /// <param name="id">The message ID.</param>
    /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The message. It is a list: containing one item that is the message itself; also containing the items forwarded if it is a merge forward message.</returns>
    public Task<LarkResponseBody<List<LarkMessageResponse>>> GetMessageInfoAsync(string id, CancellationToken cancellationToken = default)
        => GetAsync<List<LarkMessageResponse>>(string.Concat(LarkUrls.SendMessage, id), cancellationToken);

    /// <summary>
    /// Gets the chat message history.
    /// </summary>
    /// <param name="id">The chat ID.</param>
    /// <param name="pageSize">The optional page size.</param>
    /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The message list.</returns>
    public Task<LarkResponsePagingBody<LarkMessageResponse>> GetMessageHistoryAsync(string id, int? pageSize = null, CancellationToken cancellationToken = default)
        => GetItemsAsync<LarkMessageResponse>(LarkUrls.SendMessage, new LarkMessageHistoryRequest
        {
            ContainerIdType = "chat",
            ContainerId = id,
            SortType = "ByCreateTimeDesc",
            CardType = "user_card_content",
            SenderName = true,
        }, pageSize.HasValue ? new LarkPageTokenInfo(pageSize.Value) : null, cancellationToken);

    /// <summary>
    /// Gets the chat message history.
    /// </summary>
    /// <param name="options">The options.</param>
    /// <param name="paging">The paging info.</param>
    /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The message list.</returns>
    public Task<LarkResponsePagingBody<LarkMessageResponse>> GetMessageHistoryAsync(LarkMessageHistoryRequest options, LarkPageTokenInfo paging, CancellationToken cancellationToken = default)
        => GetItemsAsync<LarkMessageResponse>(LarkUrls.SendMessage, options, paging, cancellationToken);

    /// <summary>
    /// Gets the chat message history.
    /// </summary>
    /// <param name="response">The response of previous page.</param>
    /// <param name="pageSize">The optional page size.</param>
    /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The message list.</returns>
    public Task<IReadOnlyList<LarkMessageResponse>> GetMessageHistoryAsync(LarkResponsePagingBody<LarkMessageResponse> response, int? pageSize = null, CancellationToken cancellationToken = default)
        => GetItemsAsync(LarkUrls.SendMessage, response, pageSize, cancellationToken);

    /// <summary>
    /// Creates a message card.
    /// </summary>
    /// <param name="options">The request options.</param>
    /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The card identifier.</returns>
    public Task<LarkResponseBody<string>> CreateMessageCardAsync(LarkMessageJsonCardRequest options, CancellationToken cancellationToken = default)
        => PostAsync<string>(LarkUrls.CreateMessageCard, new JsonObjectNode
        {
            { "type", "card_json" },
            { "data", options.ToJson().ToString() },
        }, json => json?.TryGetStringTrimmedValue("card_id", true), cancellationToken);

    /// <summary>
    /// Creates a message card.
    /// </summary>
    /// <param name="options">The request options.</param>
    /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The card identifier.</returns>
    public Task<LarkResponseBody<string>> CreateMessageCardAsync(LarkMessageTemplateCardRequest options, CancellationToken cancellationToken = default)
        => PostAsync<string>(LarkUrls.CreateMessageCard, new JsonObjectNode
        {
            { "type", "template" },
            { "data", options.ToJson().ToString() },
        }, json => json?.TryGetStringTrimmedValue("card_id", true)!, cancellationToken);

    /// <summary>
    /// Creates a message card.
    /// </summary>
    /// <param name="cardId">The card identifier.</param>
    /// <param name="sequence">The sequence number.</param>
    /// <param name="options">The request options.</param>
    /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The card identifier.</returns>
    public Task<LarkResponseBody<string>> UpdateCardMessageAsync(string cardId, int sequence, LarkMessageJsonCardRequest options, CancellationToken cancellationToken = default)
        => PutAsync<string>(string.Concat(LarkUrls.CreateMessageCard, cardId), new JsonObjectNode
        {
            { "card", new JsonObjectNode
            {
                { "type", "card_json" },
                { "data", options.ToJson().ToString() },
            } },
            { "sequence", sequence },
        }, json => json?.TryGetStringTrimmedValue("card_id", true)!, cancellationToken);

    /// <summary>
    /// Updates an element in a message card.
    /// </summary>
    /// <param name="options">The card identifier, element identifier, and updated element value.</param>
    /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The response of the card element update request.</returns>
    public Task<LarkResponseBody> UpdateCardMessageAsync(LarkMessageElementUpdateRequest options, CancellationToken cancellationToken = default)
        => PutAsync(LarkUrls.ToUrl(LarkUrls.UpdateMessageCard, options.CardId, options.ElementId), JsonObjectNode.ConvertFrom(options), cancellationToken);

    /// <summary>
    /// Updates the text content of a streaming message card.
    /// </summary>
    /// <param name="request">The streaming message request to update.</param>
    /// <param name="textContent">The updated text content.</param>
    /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The response of the card element update request.</returns>
    public Task<LarkResponseBody> UpdateCardMessageAsync(LarkMessageStreamingRequest request, string textContent, CancellationToken cancellationToken = default)
        => UpdateCardMessageAsync(request.Update(textContent), cancellationToken);

    /// <summary>
    /// Updates the text content of a streaming message card.
    /// </summary>
    /// <param name="request">The streaming message request to update.</param>
    /// <param name="textContent">The updated text content.</param>
    /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The response of the card element update request.</returns>
    public Task<LarkResponseBody> UpdateCardMessageAsync(LarkMessageStreamingRequest request, StringBuilder textContent, CancellationToken cancellationToken = default)
        => UpdateCardMessageAsync(request.Update(textContent), cancellationToken);

    /// <summary>
    /// Updates an element in a streaming message card.
    /// </summary>
    /// <param name="request">The streaming message request to update.</param>
    /// <param name="elementValue">The updated element value.</param>
    /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The response of the card element update request.</returns>
    public Task<LarkResponseBody> UpdateCardMessageAsync(LarkMessageStreamingRequest request, JsonObjectNode elementValue, CancellationToken cancellationToken = default)
        => UpdateCardMessageAsync(request.Update(elementValue), cancellationToken);

    /// <summary>
    /// Creates a streaming interactive message request after creating its card.
    /// </summary>
    /// <param name="receiveIdType">The user identifier type, e.g. open_id, union_id, user_id, email, chat_id.</param>
    /// <param name="receiveId">The identifier of the receive user or chat group.</param>
    /// <param name="callback">A handler called on the initialized card message request options is generated.</param>
    /// <param name="options">The additional options.</param>
    /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>An instance to generate the request options to update message.</returns>
    public async Task<LarkMessageStreamingRequest?> CreateStreamingMessageRequestAsync(string receiveIdType, string receiveId, Action<LarkMessageJsonCardRequest>? callback, LarkSimpleStreamingMessageOptions? options = null, CancellationToken cancellationToken = default)
    {
        var elementId = "main_md";
        var json = new LarkMessageJsonCardRequest();
        json.Config.SetValue("streaming_mode", true);
        json.Body.SetValue("elements", new JsonArrayNode
        {
            new JsonObjectNode
            {
                { "tag", "markdown" },
                { "content", options?.Placeholder ?? string.Empty },
                { "element_id", elementId },
            },
        });
        if (options is not null)
        {
            if (options.DisableForward) json.Config.SetValue("enable_forward", false);
            if (!string.IsNullOrWhiteSpace(options.WidthMode)) json.Config.SetValue("width_mode", options.WidthMode);
            if (!string.IsNullOrWhiteSpace(options.Title)) json.Header.SetValue("title", new JsonObjectNode
            {
                { "tag", "plain_text" },
                { "content", options.Title },
            });
            if (!string.IsNullOrWhiteSpace(options.Subtitle)) json.Header.SetValue("subtitle", new JsonObjectNode
            {
                { "tag", "plain_text" },
                { "content", options.Subtitle },
            });
            if (!string.IsNullOrWhiteSpace(options.TitleBackgroundColor)) json.Header.SetValue("template", options.TitleBackgroundColor);
        }

        callback?.Invoke(json);
        var id = await CreateMessageCardAsync(json, cancellationToken);
        if (string.IsNullOrEmpty(id?.Data) || id.IsError) return null;
        return new(new()
        {
            ReceiveIdType = receiveIdType,
            ReceiveId = receiveId,
            MessageType = "interactive",
            Content = new()
            {
                { "type", "card" },
                { "data", new JsonObjectNode
                {
                    { "card_id", id.Data }
                }
                }
            }
        }, id.Data, elementId);
    }

    /// <summary>
    /// Creates the request options for streaming message.
    /// </summary>
    /// <param name="receiveIdType">The user identifier type, e.g. open_id, union_id, user_id, email, chat_id.</param>
    /// <param name="receiveId">The identifier of the receive user or chat group.</param>
    /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>An instance to generate the request options to update message.</returns>
    public Task<LarkMessageStreamingRequest?> CreateStreamingMessageRequestAsync(string receiveIdType, string receiveId, CancellationToken cancellationToken = default)
        => CreateStreamingMessageRequestAsync(receiveIdType, receiveId, null, null, cancellationToken);

    /// <summary>
    /// Creates the request options for streaming message.
    /// </summary>
    /// <param name="receiveIdType">The user identifier type, e.g. open_id, union_id, user_id, email, chat_id.</param>
    /// <param name="receiveId">The identifier of the receive user or chat group.</param>
    /// <param name="options">The additional options.</param>
    /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>An instance to generate the request options to update message.</returns>
    public Task<LarkMessageStreamingRequest?> CreateStreamingMessageRequestAsync(string receiveIdType, string receiveId, LarkSimpleStreamingMessageOptions options, CancellationToken cancellationToken = default)
        => CreateStreamingMessageRequestAsync(receiveIdType, receiveId, null, options, cancellationToken);

    /// <summary>
    /// Updates the settings of a message card.
    /// </summary>
    /// <param name="options">The card identifier and settings update options.</param>
    /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The response of the card settings update request.</returns>
    public async Task<LarkResponseBody> UpdateCardMessageSettingsAsync(LarkMessageSettingsUpdateRequest options, CancellationToken cancellationToken = default)
    {
        var http = CreateJsonHttpClient();
        var resp = await http.SendAsync(HttpMethod.Patch, LarkUrls.ToUrl(LarkUrls.UpdateMessageCardSettings, options.CardId), HttpClientExtensions.CreateJsonContent(options), cancellationToken);
        return new(resp);
    }

    /// <summary>
    /// Finishes a streaming message request and updates its message card settings.
    /// </summary>
    /// <param name="options">The streaming message request to finish.</param>
    /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The response of the card settings update request.</returns>
    public Task<LarkResponseBody> UpdateCardMessageSettingsAsync(LarkMessageStreamingRequest options, CancellationToken cancellationToken = default)
        => UpdateCardMessageSettingsAsync(options.Finish(), cancellationToken);

    /// <summary>
    /// Creates an interactive card and sends it to a user identified by open ID.
    /// </summary>
    /// <param name="receiveIdType">The user identifier type, e.g. open_id, union_id, user_id, email, chat_id.</param>
    /// <param name="receiveId">The identifier of the receive user or chat group.</param>
    /// <param name="req">The interactive card request.</param>
    /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The message sending response, or an error response if the recipient identifier is blank or card creation fails.</returns>
    public async Task<LarkResponseBody<LarkMessageResponse>> SendMessageAsync(string receiveIdType, string receiveId, LarkMessageJsonCardRequest req, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(receiveId)) return new(true, "The user identifier is null.");
        var card = await CreateMessageCardAsync(req);
        if (string.IsNullOrWhiteSpace(card?.Data) || card.IsError) return new(true, card?.Message ?? "Create message interactive card failed.");
        var info = new LarkMessageRequest(receiveIdType ?? "open_id", receiveId)
        {
            Id = Guid.NewGuid().ToString(),
        };
        info.SetCard(card.Data);
        var resp = await SendMessageAsync(info, cancellationToken);
        return resp;
    }

    /// <summary>
    /// Creates an interactive card and sends it to a user identified by open ID.
    /// </summary>
    /// <param name="userOpenId">The recipient user open ID.</param>
    /// <param name="req">The interactive card request.</param>
    /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The message sending response, or an error response if the recipient identifier is blank or card creation fails.</returns>
    public Task<LarkResponseBody<LarkMessageResponse>> SendMessageAsync(string userOpenId, LarkMessageJsonCardRequest req, CancellationToken cancellationToken = default)
        => SendMessageAsync("open_id", userOpenId, req, cancellationToken);

    /// <summary>
    /// Creates and sends an interactive card to each distinct user open ID.
    /// </summary>
    /// <param name="userOpenIds">The recipient user open IDs.</param>
    /// <param name="req">The interactive card request.</param>
    /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>An asynchronous sequence of sending results.</returns>
    /// <remarks>Blank and duplicate user identifiers are skipped.</remarks>
    public async IAsyncEnumerable<LarkMessageSendResult> SendMessageAsync(IEnumerable<string> userOpenIds, LarkMessageJsonCardRequest req, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var ids = new List<string>();
        foreach (var userId in userOpenIds)
        {
            if (string.IsNullOrWhiteSpace(userId) || ids.Contains(userId)) continue;
            ids.Add(userId);
            var resp = await SendMessageAsync(userId, req, cancellationToken);
            if (resp?.Data is null) yield return new(null, true, new(userId), resp?.Message ?? "Send message failed.");
            else yield return new(resp.Data.Id, resp.IsError, new(userId), resp.Message ?? (resp.IsError ? "Send message failed." : "Send message succeeded."));
        }
    }

    /// <summary>
    /// Creates and sends an interactive card to each distinct user.
    /// </summary>
    /// <param name="users">The recipients containing user open IDs and optional names.</param>
    /// <param name="req">The interactive card request.</param>
    /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>An asynchronous sequence of sending results.</returns>
    /// <remarks>Users with blank or duplicate identifiers are skipped.</remarks>
    public async IAsyncEnumerable<LarkMessageSendResult> SendMessageAsync(IEnumerable<LarkIdNameInfo> users, LarkMessageJsonCardRequest req, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var ids = new List<string>();
        foreach (var user in users)
        {
            if (string.IsNullOrWhiteSpace(user?.Id) || ids.Contains(user.Id)) continue;
            ids.Add(user.Id);
            var resp = await SendMessageAsync(user.Id, req, cancellationToken);
            if (resp?.Data is null) yield return new(null, true, user, resp?.Message ?? "Send message failed.");
            else yield return new(resp.Data.Id, resp.IsError, user, resp.Message ?? (resp.IsError ? "Send message failed." : "Send message succeeded."));
        }
    }

    /// <summary>
    /// Downloads an image previously uploaded for a message.
    /// </summary>
    /// <param name="id">The image key.</param>
    /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The image stream, or null if <paramref name="id"/> is blank.</returns>
    public async Task<Stream?> DownloadMessageImageAsync(string id, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(id)) return null;
        var http = CreateJsonHttpClient<Stream>();
        var resp = await http.GetAsync(string.Concat(LarkUrls.DownloadMessageImageUploaded, id), cancellationToken);
        return resp;
    }

    /// <summary>
    /// Downloads a file previously uploaded for a message.
    /// </summary>
    /// <param name="id">The file key.</param>
    /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The file stream, or null if <paramref name="id"/> is blank.</returns>
    public async Task<Stream?> DownloadMessageFileAsync(string id, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(id)) return null;
        var http = CreateJsonHttpClient<Stream>();
        var resp = await http.GetAsync(string.Concat(LarkUrls.DownloadMessageFileUploaded, id), cancellationToken);
        return resp;
    }

    /// <summary>
    /// Downloads a file or image associated with a message.
    /// </summary>
    /// <param name="messageId">The message identifier.</param>
    /// <param name="fileId">The file or image key.</param>
    /// <param name="fileType">The resource type, or null to use <c>file</c>.</param>
    /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The file stream, or null if the message or file identifier is blank.</returns>
    public async Task<Stream?> DownloadMessageFileAsync(string messageId, string fileId, string fileType, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(messageId) || string.IsNullOrWhiteSpace(fileId)) return null;
        var http = CreateJsonHttpClient<Stream>();
        var resp = await http.GetAsync(LarkUrls.ToUrl(LarkUrls.DownloadMessageFile, new QueryData
        {
            { "type", fileType ?? "file" },
        }, messageId, fileId), cancellationToken);
        return resp;
    }

    /// <summary>
    /// Downloads the file content associated with a supported message type.
    /// </summary>
    /// <param name="message">The message containing the message type, identifier, and file or image key.</param>
    /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The associated file stream, or null if the message is unsupported or does not contain a file key.</returns>
    public async Task<Stream?> DownloadMessageFileAsync(LarkMessageResponse message, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(message.MessageType)) return null;
        var content = message.Content?.Content;
        if (content is null) return null;
        switch (message.MessageType)
        {
            case "image":
                return await DownloadMessageFileAsync(message.Id, content.TryGetStringTrimmedValue("image_key", true), "image", cancellationToken);
            case "file":
            case "folder":
            case "audio":
            case "media":
            case "sticker":
                return await DownloadMessageFileAsync(message.Id, content.TryGetStringTrimmedValue("file_key", true), "file", cancellationToken);
            default:
                return null;
        }
    }

    /// <summary>
    /// Gets the message groups.
    /// </summary>
    /// <param name="options">The options for listing the message groups.</param>
    /// <param name="page">The page size and token information.</param>
    /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The response body of the message group creation request.</returns>
    public Task<LarkResponsePagingBody<BaseLarkMessageGroupInfo>> ListMessageGroupAsync(LarkBasicResourceListRequestOptions? options, LarkPageTokenInfo page, CancellationToken cancellationToken = default)
        => GetItemsAsync<BaseLarkMessageGroupInfo>(LarkUrls.MessageGroup, options, page, cancellationToken);

    /// <summary>
    /// Gets a specific message group.
    /// </summary>
    /// <param name="id">The chat identifier.</param>
    /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The response body of the message group creation request.</returns>
    public Task<LarkResponseBody<LarkMessageGroupInfo>> GetMessageGroupAsync(string id, CancellationToken cancellationToken = default)
        => GetAsync<LarkMessageGroupInfo>(string.Concat(LarkUrls.MessageGroup, id), cancellationToken);

    /// <summary>
    /// Gets a specific message group.
    /// </summary>
    /// <param name="id">The chat identifier.</param>
    /// <param name="options">The options for creating the message group.</param>
    /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The response body of the message group creation request.</returns>
    public Task<LarkResponseBody<LarkMessageGroupInfo>> GetMessageGroupAsync(string id, LarkUserIdTypeRequestOptions? options, CancellationToken cancellationToken = default)
        => GetAsync<LarkMessageGroupInfo>(LarkUrls.ToUrl(string.Concat(LarkUrls.MessageGroup, id), options), cancellationToken);

    /// <summary>
    /// Creates a message group.
    /// </summary>
    /// <param name="options">The options for creating the message group.</param>
    /// <param name="body">The body of the message group creation request.</param>
    /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The response body of the message group creation request.</returns>
    public Task<LarkResponseBody<LarkMessageGroupInfo>> CreateMessageGroupAsync(LarkMessageGroupCreationRequest options, LarkMessageGroupCreationInfo body, CancellationToken cancellationToken = default)
        => PostAsync<LarkMessageGroupInfo>(LarkUrls.ToUrl(LarkUrls.MessageGroup, options), JsonObjectNode.ConvertFrom(body), cancellationToken);

    /// <summary>
    /// Updates a message group.
    /// </summary>
    /// <param name="id">The chat identifier.</param>
    /// <param name="delta">The delta of the message group update.</param>
    /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The response body of the message group update request.</returns>
    public Task<LarkResponseBody> UpdateMessageGroupAsync(string id, JsonObjectNode delta, CancellationToken cancellationToken = default)
        => PutAsync(string.Concat(LarkUrls.MessageGroup, id), delta, cancellationToken);

    /// <summary>
    /// Updates a message group.
    /// </summary>
    /// <param name="id">The chat identifier.</param>
    /// <param name="name">The new name of the message group.</param>
    /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The response body of the message group update request.</returns>
    public Task<LarkResponseBody> RenameMessageGroupAsync(string id, string name, CancellationToken cancellationToken = default)
        => PutAsync(string.Concat(LarkUrls.MessageGroup, id), new JsonObjectNode
        {
            { "name", name }
        }, cancellationToken);

    /// <summary>
    /// Gets a specific message group.
    /// </summary>
    /// <param name="id">The chat identifier.</param>
    /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The response body of the message group creation request.</returns>
    public async Task<LarkResponseBody> DeleteMessageGroupAsync(string id, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(id)) return new(true, "The chat identifier should not be empty.");
        var http = CreateJsonHttpClient();
        var resp = await http.SendAsync(HttpMethod.Delete, string.Concat(LarkUrls.DeleteDocsBlocks, id), cancellationToken);
        return new(resp);
    }

    public Task<LarkResponsePagingBody> GetMessageGroupUsersAsync(string id, LarkPageTokenInfo page, CancellationToken cancellationToken = default)
        => GetMessageGroupUsersAsync(new LarkMessageGroupMemberListRequest
        {
            Id = id,
        }, page, cancellationToken);

    public async Task<LarkResponsePagingBody> GetMessageGroupUsersAsync(string id, CancellationToken cancellationToken = default)
    {
        var paging = new LarkPageTokenInfo(50);
        var resp = await GetMessageGroupUsersAsync(id, paging, cancellationToken);
        await LarkApiUtils.LoadAllPagesAsync(resp, paging.Size, GetMessageGroupUsersAsync, cancellationToken).Take(500).CountAsync(cancellationToken);
        return resp;
    }

    public Task<LarkResponsePagingBody> GetMessageGroupUsersAsync(LarkMessageGroupMemberListRequest? options, LarkPageTokenInfo page, CancellationToken cancellationToken = default)
        => GetItemsAsync(LarkUrls.ToUrl(LarkUrls.MessageGroupMembers, options.Id), options, page, cancellationToken);

    public async Task<LarkResponsePagingBody> GetMessageGroupUsersAsync(LarkMessageGroupMemberListRequest? options, bool loadAll, CancellationToken cancellationToken = default)
    {
        var paging = new LarkPageTokenInfo(50);
        var resp = await GetMessageGroupUsersAsync(options, paging, cancellationToken);
        if (loadAll) await LarkApiUtils.LoadAllPagesAsync(resp, paging.Size, GetMessageGroupUsersAsync, cancellationToken).CountAsync(cancellationToken);
        return resp;
    }

    public Task<IReadOnlyList<JsonObjectNode>> GetMessageGroupUsersAsync(LarkResponsePagingBody resp, int? pageSize, CancellationToken cancellationToken = default)
        => GetItemsAsync(LarkUrls.ToUrl(LarkUrls.MessageGroupMembers, (resp.Query as LarkMessageGroupMemberListRequest).Id), resp, pageSize, cancellationToken);

    public Task<LarkResponseBody<LarkIdsOperationResult>> AddMessageGroupUsersAsync(string id, LarkMessageGroupMemberAddRequest? options, IEnumerable<string> userIds, CancellationToken cancellationToken = default)
        => PostAsync<LarkIdsOperationResult>(LarkUrls.ToUrl(LarkUrls.MessageGroupMembers, options, id), new()
        {
            { "id_list", userIds }
        }, cancellationToken);

    public Task<LarkResponseBody> AddMessageGroupManagerAsync(string id, LarkMessageGroupMemberAddRequest? options, IEnumerable<string> userIds, CancellationToken cancellationToken = default)
        => PostAsync(LarkUrls.ToUrl(LarkUrls.MessageGroupManager, options, id), new()
        {
            { "manager_ids", userIds }
        }, cancellationToken);

    public async Task<LarkResponseBody<LarkIdsOperationResult>> DeleteMessageGroupUsersAsync(string id, BaseLarkMessageGroupMemberRequest? options, IEnumerable<string> userIds, CancellationToken cancellationToken = default)
    {
        var http = CreateJsonHttpClient();
        var resp = await http.SendJsonAsync(HttpMethod.Delete, LarkUrls.ToUrl(LarkUrls.MessageGroupManager, options), new JsonObjectNode
        {
            { "id_list", userIds }
        }, cancellationToken);
        return new(resp);
    }

    public Task ListMessageFavorLinksAsync(string id, CancellationToken cancellationToken = default)
        => GetAsync(LarkUrls.ToUrl(LarkUrls.ListMessageFavorLink, id), cancellationToken);

    public Task<LarkResponseBody> AddMessageFavorLinkAsync(string id, LarkMessageFavorLinkInfo link, CancellationToken cancellationToken = default)
        => PostAsync(LarkUrls.ToUrl(LarkUrls.AddMessageFavorLink, id), new JsonObjectNode
        {
            { "chat_tabs", new JsonArrayNode
            {
                link.ToJson(),
            } },
        }, cancellationToken);

    public Task<LarkResponseBody> AddMessageFavorLinkAsync(string id, IEnumerable<LarkMessageFavorLinkInfo> links, CancellationToken cancellationToken = default)
        => PostAsync(LarkUrls.ToUrl(LarkUrls.AddMessageFavorLink, id), new JsonObjectNode
        {
            { "chat_tabs", links.ToJsonArrayNode() },
        }, cancellationToken);

    /// <summary>
    /// Sends a streaming message and periodically updates its card with asynchronous response content.
    /// </summary>
    /// <param name="task">An optional task to await before sending the message.</param>
    /// <param name="request">The streaming message request.</param>
    /// <param name="response">The asynchronous sequence of text fragments to append and display.</param>
    /// <param name="delaySeconds">The minimum interval, in seconds, between card updates; values below one use one second.</param>
    /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The complete accumulated response text, or null if <paramref name="request"/> is null.</returns>
    /// <remarks>The method attempts to finish the streaming card settings even if response processing fails.</remarks>
    public async Task<string?> SendResponseAsync(Task? task, LarkMessageStreamingRequest request, IAsyncEnumerable<string> response, int delaySeconds, CancellationToken cancellationToken = default)
    {
        if (request is null) return null;
        if (task is not null)
        {
            await task;
            task = null;
        }

        await SendMessageAsync(request, cancellationToken);
        if (delaySeconds < 1) delaySeconds = 1;
        var sb = new StringBuilder();
        try
        {
            var tick = DateTime.Now.AddSeconds(-delaySeconds);
            await foreach (var update in response)
            {
                sb.Append(update);
                if ((DateTime.Now - tick).TotalSeconds > delaySeconds)
                {
                    if (task is null)
                    {
                        task = UpdateCardMessageAsync(request.Update(sb), cancellationToken);
                    }
                    else if (task.IsCompleted)
                    {
                        try
                        {
                            await task;
                        }
                        catch (FailedHttpException)
                        {
                        }
                        catch (InvalidOperationException)
                        {
                        }
                        finally
                        {
                            tick = DateTime.Now;
                            task = null;
                        }
                    }
                }
            }

            if (task is not null)
            {
                try
                {
                    await task;
                }
                catch (FailedHttpException)
                {
                }
                catch (InvalidOperationException)
                {
                }
            }

            await UpdateCardMessageAsync(request.Update(sb), cancellationToken);
        }
        catch (OutOfMemoryException)
        {
        }
        catch (Exception ex)
        {
            task = null;
            if (sb.Length > 0)
            {
                sb.AppendLine();
                sb.AppendLine();
            }

            sb.Append("> __Error__");
            if (ex is FailedHttpException httpEx && httpEx.StatusCode.HasValue)
            {
                sb.Append(" [HTTP status ");
                sb.Append((int)httpEx.StatusCode);
                if (!string.IsNullOrWhiteSpace(httpEx.ReasonPhrase))
                {
                    sb.Append(' ');
                    sb.Append(httpEx.ReasonPhrase);
                }

                sb.Append("] ");
            }
            else
            {
                sb.Append(" [");
                sb.Append(ex.GetType().Name);
                sb.Append("] ");
            }

            sb.Append(ex.Message);
            try
            {
                await UpdateCardMessageAsync(request.Update(sb), cancellationToken);
            }
            catch (Exception)
            {
            }

            if (ex.GetType().Name != "ClientResultException" && ex is not InvalidOperationException) throw;
        }
        finally
        {
            try
            {
                await UpdateCardMessageSettingsAsync(request.Finish(), cancellationToken);
            }
            catch (Exception)
            {
            }
        }

        return sb.ToString();
    }

    /// <summary>
    /// Sends a streaming message and updates its card with asynchronous response content at two-second intervals.
    /// </summary>
    /// <param name="request">The streaming message request.</param>
    /// <param name="response">The asynchronous sequence of text fragments to append and display.</param>
    /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The complete accumulated response text, or null if <paramref name="request"/> is null.</returns>
    public Task<string?> SendResponseAsync(LarkMessageStreamingRequest request, IAsyncEnumerable<string> response, CancellationToken cancellationToken = default)
        => SendResponseAsync(null, request, response, 2, cancellationToken);

    /// <summary>
    /// Registers an event.
    /// </summary>
    /// <param name="type">The event type.</param>
    /// <param name="handler">The handler to register.</param>
    public void RegisterEvent(string type, Action<LarkEventMessageArgs> handler)
    {
        if (type is null) return;
        type = type.Trim();
        if (string.IsNullOrEmpty(type) || handler is null) return;
        if (!handlers.TryGetValue(type, out var h) || h is null)
        {
            h = [];
            handlers[type] = h;
        }

        h.Add(handler);
    }

    /// <summary>
    /// Removes a specific event.
    /// </summary>
    /// <param name="type">The event type.</param>
    /// <param name="handler">The handler to remove.</param>
    public void RemoveEvent(string type, Action<LarkEventMessageArgs> handler)
    {
        if (type is null) return;
        type = type.Trim();
        if (string.IsNullOrEmpty(type) || handler is null) return;
        if (!handlers.TryGetValue(type, out var h) || h is null) return;
        h.Remove(handler);
    }

    /// <summary>
    /// Occurs on event received.
    /// </summary>
    /// <param name="json">The raw data.</param>
    /// <returns>true if the event message is valid; otherwise, false.</returns>
    public bool OnEventReceived(JsonObjectNode json)
    {
        var args = LarkApiUtils.ToEventMessage(json);
        if (args is null) return false;
        return OnEventReceived(args);
    }

    /// <summary>
    /// Occurs on event received.
    /// </summary>
    /// <param name="args">The raw data.</param>
    /// <returns>true if the event message is valid; otherwise, false.</returns>
    internal bool OnEventReceived(LarkEventMessageArgs args)
    {
        if (args is null || args.Body is null) return false;
        if (!handlers.TryGetValue(args.EventType, out var h)) return true;
        foreach (var handler in h)
        {
            handler?.Invoke(args);
        }

        return true;
    }
}
