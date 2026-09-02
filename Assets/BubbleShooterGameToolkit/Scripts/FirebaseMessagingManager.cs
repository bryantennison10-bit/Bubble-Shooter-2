using System.Collections;
using Firebase;
using Firebase.Messaging;
using UnityEngine;

public class FirebaseMessagingManager : MonoBehaviour
{
    public static FirebaseMessagingManager instance { get; private set; }

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
#if !UNITY_EDITOR
        StartCoroutine(InitFirebase());
#else
        Debug.Log("Firebase Messaging: Skipped in Editor.");
#endif
    }

    private IEnumerator InitFirebase()
    {
        var dependencyTask = FirebaseApp.CheckAndFixDependenciesAsync();
        yield return new WaitUntil(() => dependencyTask.IsCompleted);

        if (dependencyTask.Result == DependencyStatus.Available)
        {
#if UNITY_ANDROID
            yield return RequestAndroidNotificationPermission();
#endif
            FirebaseMessaging.TokenReceived   += OnTokenReceived;
            FirebaseMessaging.MessageReceived += OnMessageReceived;
            FirebaseMessaging.RequestPermissionAsync();
            Debug.Log("Firebase Messaging initialized.");
        }
        else
        {
            Debug.LogError("Firebase dependencies not available: " + dependencyTask.Result);
        }
    }

#if UNITY_ANDROID
    private IEnumerator RequestAndroidNotificationPermission()
    {
        if (UnityEngine.Android.Permission.HasUserAuthorizedPermission("android.permission.POST_NOTIFICATIONS"))
            yield break;

        UnityEngine.Android.Permission.RequestUserPermission("android.permission.POST_NOTIFICATIONS");
        yield return new WaitForSeconds(1f);
    }
#endif

    void OnTokenReceived(object sender, TokenReceivedEventArgs e)
    {
        Debug.Log("FCM Token: " + e.Token);
    }

    void OnMessageReceived(object sender, MessageReceivedEventArgs e)
    {
        if (e.Message.Notification != null)
        {
            Debug.Log("Notification Title: " + e.Message.Notification.Title);
            Debug.Log("Notification Body: "  + e.Message.Notification.Body);
        }
    }

    void OnDestroy()
    {
#if !UNITY_EDITOR
        FirebaseMessaging.TokenReceived   -= OnTokenReceived;
        FirebaseMessaging.MessageReceived -= OnMessageReceived;
#endif
    }
}
