using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using System.Diagnostics;
using System.Text;

public class NuwaManager : MonoBehaviour
{
    private Process nuwaProcess;

    void Start()
    {
        StartNuwaProcess();
    }

    void OnDestroy()
    {
        StopNuwaProcess();
    }

    void StartNuwaProcess()
    {
        try
        {
            ProcessStartInfo startInfo = new ProcessStartInfo();
            string nuwaName = "nuwa_mac_intel/nuwa/nuwa"; // 适当调整路径和文件名
            string nuwaPath = Path.Combine(Application.dataPath, "Tools/" + nuwaName);
            startInfo.FileName = nuwaPath;
            startInfo.UseShellExecute = false;
            startInfo.RedirectStandardError = true; // 重定向标准错误输出
            // 设置工作目录
            string workingDirectory = Path.Combine(Application.dataPath, "Tools/nuwa_mac_intel");
            startInfo.WorkingDirectory = workingDirectory;

            
            nuwaProcess = new Process();
            nuwaProcess.StartInfo = startInfo;
            nuwaProcess.EnableRaisingEvents = true; // 启用进程事件
            nuwaProcess.Exited += (sender, e) => 
            {
                UnityEngine.Debug.LogError("Nuwa process exited unexpectedly.");
                if (!nuwaProcess.StandardError.EndOfStream)
                {
                    string error = nuwaProcess.StandardError.ReadToEnd();
                    UnityEngine.Debug.LogError("Nuwa Error: " + error);
                }
            };

            nuwaProcess.Start();

            // 如果进程启动后立即退出，可能是启动失败
            if (nuwaProcess.HasExited)
            {
                UnityEngine.Debug.LogError("Failed to start Nuwa process. Please check the configuration and permissions.");
            }
            else
            {
                
                UnityEngine.Debug.Log("Nuwa process started successfully.");
            }
        }
        catch (System.Exception e)
        {
            UnityEngine.Debug.LogError("Exception occurred while starting Nuwa process: " + e.Message);
        }
    }

    void StopNuwaProcess()
    {
        if (nuwaProcess != null && !nuwaProcess.HasExited)
        {
            nuwaProcess.Kill();
            nuwaProcess.Dispose();
            UnityEngine.Debug.Log("Nuwa process stopped.");
        }
    }
}
