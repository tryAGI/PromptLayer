#nullable enable

namespace PromptLayer
{
    public partial interface IOtlpClient
    {
        /// <summary>
        /// Ingest Traces (OTLP)
        /// </summary>
        /// <param name="contentType"></param>
        /// <param name="contentEncoding"></param>
        /// <param name="closeAfter">
        /// Default Value: false
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::PromptLayer.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> IngestOtlpTracesWithProtobufAsBytesAsync(
            global::PromptLayer.IngestOtlpTracesContentType contentType,

            byte[] request,
            global::PromptLayer.IngestOtlpTracesContentEncoding? contentEncoding = default,
            bool? closeAfter = default,
            global::PromptLayer.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Ingest Traces (OTLP)
        /// </summary>
        /// <param name="contentType"></param>
        /// <param name="contentEncoding"></param>
        /// <param name="closeAfter">
        /// Default Value: false
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::PromptLayer.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.IO.Stream> IngestOtlpTracesWithProtobufAsBytesAsStreamAsync(
            global::PromptLayer.IngestOtlpTracesContentType contentType,

            byte[] request,
            global::PromptLayer.IngestOtlpTracesContentEncoding? contentEncoding = default,
            bool? closeAfter = default,
            global::PromptLayer.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Ingest Traces (OTLP)
        /// </summary>
        /// <param name="contentType"></param>
        /// <param name="contentEncoding"></param>
        /// <param name="closeAfter">
        /// Default Value: false
        /// </param>
        /// <param name="request"></param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::PromptLayer.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::PromptLayer.AutoSDKHttpResponse<global::System.IO.Stream>> IngestOtlpTracesWithProtobufAsBytesAsStreamAsResponseAsync(
            global::PromptLayer.IngestOtlpTracesContentType contentType,

            byte[] request,
            global::PromptLayer.IngestOtlpTracesContentEncoding? contentEncoding = default,
            bool? closeAfter = default,
            global::PromptLayer.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Ingest Traces (OTLP)
        /// </summary>
        /// <param name="contentType"></param>
        /// <param name="contentEncoding"></param>
        /// <param name="closeAfter">
        /// Default Value: false
        /// </param>
        /// <param name="request"></param>
        /// <param name="destination">The buffer writer the response body is written to without materializing a byte array.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <exception cref="global::PromptLayer.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> IngestOtlpTracesWithProtobufAsBytesWriteToAsync(
            global::PromptLayer.IngestOtlpTracesContentType contentType,

            byte[] request,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::PromptLayer.IngestOtlpTracesContentEncoding? contentEncoding = default,
            bool? closeAfter = default,
            global::PromptLayer.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Ingest Traces (OTLP)
        /// </summary>
        /// <param name="contentType"></param>
        /// <param name="contentEncoding"></param>
        /// <param name="closeAfter">
        /// Default Value: false
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::PromptLayer.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::PromptLayer.AutoSDKHttpResponse<byte[]>> IngestOtlpTracesWithProtobufAsBytesAsResponseAsync(
            global::PromptLayer.IngestOtlpTracesContentType contentType,

            byte[] request,
            global::PromptLayer.IngestOtlpTracesContentEncoding? contentEncoding = default,
            bool? closeAfter = default,
            global::PromptLayer.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Ingest Traces (OTLP)
        /// </summary>
        /// <param name="contentType"></param>
        /// <param name="contentEncoding"></param>
        /// <param name="closeAfter">
        /// Default Value: false
        /// </param>
        /// <param name="request">The request body bytes. The memory is sent without copying it into an array and is resent as-is on retries; keep it valid and unmodified until the call completes.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::PromptLayer.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> IngestOtlpTracesWithProtobufAsBytesAsync(
            global::PromptLayer.IngestOtlpTracesContentType contentType,

            global::System.ReadOnlyMemory<byte> request,
            global::PromptLayer.IngestOtlpTracesContentEncoding? contentEncoding = default,
            bool? closeAfter = default,
            global::PromptLayer.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Ingest Traces (OTLP)
        /// </summary>
        /// <param name="contentType"></param>
        /// <param name="contentEncoding"></param>
        /// <param name="closeAfter">
        /// Default Value: false
        /// </param>
        /// <param name="request">The request body bytes. The memory is sent without copying it into an array and is resent as-is on retries; keep it valid and unmodified until the call completes.</param>
        /// <param name="destination">The buffer writer the response body is written to chunk by chunk, without materializing a byte array. If the call fails after some body bytes were read, the destination may already contain a partial body.</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::PromptLayer.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> IngestOtlpTracesWithProtobufAsBytesWriteToAsync(
            global::PromptLayer.IngestOtlpTracesContentType contentType,

            global::System.ReadOnlyMemory<byte> request,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::PromptLayer.IngestOtlpTracesContentEncoding? contentEncoding = default,
            bool? closeAfter = default,
            global::PromptLayer.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}