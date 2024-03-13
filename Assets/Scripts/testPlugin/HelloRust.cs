using System.Runtime.InteropServices;
using UnityEngine;
using System.Runtime.InteropServices;
using UnityEngine;
using System;

public class HelloRust : MonoBehaviour
{
    [DllImport("unity_rust_plugin", CallingConvention = CallingConvention.Cdecl)]
    private static extern IntPtr init(string llm_url, string openai_key, string model);

    [DllImport("unity_rust_plugin", CallingConvention = CallingConvention.Cdecl)]
    private static extern IntPtr call_llm(string prompt);

    [DllImport("libc", CallingConvention = CallingConvention.Cdecl)]
    private static extern void free(IntPtr ptr);

    void Start()
    {
       
        // 更新init调用以匹配新的Rust函数签名和使用第三方API信息
        init("https://api.qaqgpt.com/v1/chat/completions", "sk-sygJA3hjo2jnvQy4301c3f5110E347Da8554374121965aB9", "gpt-3.5-turbo-16k");
        IntPtr resultPtr = call_llm("Hello from Unity 你的名字是什么！");
        string result = Marshal.PtrToStringAnsi(resultPtr);
        Debug.Log($"Result from Rust: {result}");
        free(resultPtr); // 确保释放由Rust分配的内存.
    }
}