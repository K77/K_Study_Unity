//https://www.blinkedu.cn/index.php/2021/08/19/unity%E5%AE%9E%E7%8E%B0%E6%96%AD%E7%82%B9%E7%BB%AD%E4%BC%A0%E4%B8%8B%E8%BD%BD%E5%8A%9F%E8%83%BD/



using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.IO;
using UnityEngine.Networking;

public enum ErrorCode
{
    DownloadContentEmpty,    // 需要下载的文件内容为空
    TempFileMissing,            // 临时文件丢失
}

/// <summary>
/// 下载出错
/// </summary>
/// <param name="errorCode">错误码
/// <param name="message">错误信息
public delegate void ErrorEventHandler(ErrorCode errorCode, string message);

/// 下载完成
/// </summary>
/// <param name="message">完成信息
public delegate void CompletedEventHandler(string message);

/// 下载进度
/// </summary>
/// <param name="prg">当前进度
/// <param name="currLength">当前下载完成的长度
/// <param name="totalLength">文件总长度
public delegate void ProgressEventHandler(float prg, long currLength, long totalLength);

public class DownloadHandler : DownloadHandlerScript
{
    private string savePath = null; // 保存到的路径
    private string tempPath = null; // 下载临时文件路径
    private long currLength = 0; // 当前已经下载的数据长度
    private long totalLength = 0; // 文件总数据长度
    private long contentLength = 0; // 本次需要下载的数据长度
    private FileStream fileStream = null; // 文件流，用来将接收到的数据写入文件
    private ErrorEventHandler onError = null; // 出错回调
    private CompletedEventHandler onCompleted = null; // 完成回调
    private ProgressEventHandler onProgress = null; // 进度回调

    public DownloadHandler(string savePath, CompletedEventHandler onCompleted, ProgressEventHandler onProgress,
        ErrorEventHandler onError)
    {
        this.savePath = savePath.Replace("\\", "/");
        this.onCompleted = onCompleted;
        this.onProgress = onProgress;
        this.onError = onError;
        this.tempPath = savePath + ".temp";
        fileStream = new FileStream(tempPath, FileMode.OpenOrCreate, FileAccess.ReadWrite);
        currLength = fileStream.Length;
        fileStream.Position = currLength;
    }

    public long CurrLength
    {
        get { return currLength; }
    }

    public long TotalLength
    {
        get { return totalLength; }
    }

    /// 在收到 Content-Length 标头调用的回调。
    /// </summary>
    /// <param name="contentLength">
    protected override void ReceiveContentLengthHeader(ulong contentLength)
    {
        this.contentLength = (long) contentLength;
        totalLength = this.contentLength + currLength;
    }

    /// 从远程服务器收到数据时调用的回调。
    /// </summary>
    /// <param name="data">
    /// <param name="dataLength">

    protected override bool ReceiveData(byte[] data, int dataLength)
    {
        // 如果下载的数据长度小于等于0,就结束下载
        if (contentLength <= 0 || data == null || data.Length <= 0)
        {
            return false;
        }

        fileStream.Write(data, 0, dataLength);
        currLength += dataLength;
        onProgress?.Invoke(currLength * 1.0f / totalLength, currLength, totalLength);
        return true;
    }


    /// 在从远程服务器接收所有数据后调用的回调

    protected override void CompleteContent()
    {
        // 接收完成所有数据后，首先关闭文件流
        Close();
        // 如果服务器上不存在该文件，请求下载的内容长度会为0
        // 所以需要特殊处理这种情况
        if (contentLength <= 0)
        {
            onError(ErrorCode.DownloadContentEmpty, "下载内容长度为0");
            return;
        }
        // 如果下载完成后，临时文件如果被意外删除了，也抛出错误提示
        if (!File.Exists(tempPath))
        {
            onError(ErrorCode.TempFileMissing, "下载临时缓存文件丢失");
            return;
        }
        // 如果下载的文件已经存在，就删除原文件
        if (File.Exists(savePath))
        {
            File.Delete(savePath);
        }
        // 通过了以上的校验后，就将临时文件移动到目标路径，下载成功
        File.Move(tempPath, savePath);
        onCompleted("下载文件完成");
    }

    // 关闭
    public void Close()
    {
        if (fileStream == null) return;
        fileStream.Close();
        fileStream.Dispose();
        fileStream = null;
    }
}

public class Downloader
{
    private string url = null; // 需要下载的文件的地址
    private string savePath = null; // 保存的路径
    private UnityWebRequest request = null; // Unity中用来与Web服务器进行通信的类
    private DownloadHandler downloadHandler = null; // 我们自己实现的下载处理类
    private ErrorEventHandler onError = null; // 出错回调
    private CompletedEventHandler onCompleted = null; // 完成回调
    private ProgressEventHandler onProgress = null; // 进度回调

    public Downloader(string url, string savePath, CompletedEventHandler onCompleted, ProgressEventHandler onProgress,
        ErrorEventHandler onError)
    {
        this.url = url;
        this.savePath = savePath;
        this.onCompleted = onCompleted;
        this.onProgress = onProgress;
        this.onError = onError;
    }

    /// <summary>
    /// 开始下载
    /// </summary>
    /// <param name="timeout">超时时间（秒）
    public void Start(int timeout = 10)
    {
        request = UnityWebRequest.Get(url);
        if (!string.IsNullOrEmpty(savePath))
        {
            request.timeout = timeout;
            request.disposeDownloadHandlerOnDispose = true;
            downloadHandler = new DownloadHandler(savePath, onCompleted, onProgress, onError);
            // 这里是设置http的请求头
            // range表示请求资源的部分内容（不包括响应头的大小），单位是byte
            request.SetRequestHeader("range", $"bytes={downloadHandler.CurrLength}-");
            request.downloadHandler = downloadHandler;
        }
        request.SendWebRequest();
    }

    /// <summary>
    /// 清理
    /// </summary>
    public void Dispose()
    {
        onError = null;
        onCompleted = null;
        onProgress = null;
        if (request!=null)
        {
            // 如果下载没有完成，就中止
            if (!request.isDone)
                request.Abort();
            request.Dispose();
            request = null;
        }
    }
}