using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Properties;
using UnityEngine;
using UnityEngine.UIElements;

namespace ToolkitTests
{
    [RequireComponent(typeof(UIDocument))]
    public class DialogueWindow : MonoBehaviour
    {
        [SerializeField] private UIDocument uiDoc;
        [SerializeField] private DialogueData data;

        private void OnValidate()
        {
            if (uiDoc == null)
                uiDoc = GetComponent<UIDocument>();
        }

        private void Awake()
        {
            var rootEl = uiDoc.rootVisualElement;
            rootEl.dataSource = data;

            var list = rootEl.Q<ListView>("MessagesList");
            list.SetBinding("itemsSource", new DataBinding() { dataSourcePath = new PropertyPath("Messages") });

            var sendBtn = rootEl.Q<Button>("SendButton");
            sendBtn.RegisterCallback<ClickEvent>(OnSendClicked);

            StartCoroutine(SendInitialMessage());
        }

        private IEnumerator SendInitialMessage()
        {
            for (int i = 0; i < 200; i++)
            {
                data.Messages.Add(new MessageData() { Message = $"message {i}" });
                yield return null;
            }
        }

        private void OnSendClicked(ClickEvent evt)
        {
            if (string.IsNullOrEmpty(data.SendingMessage))
                return;

            data.Messages.Add(new MessageData() { Message = data.SendingMessage });
            data.SendingMessage = string.Empty;
        }
    }

    [Serializable]
    public class DialogueData
    {
        public List<MessageData> Messages;
        public string SendingMessage;
    }

    [Serializable]
    public struct MessageData
    {
        [TextArea(5, 10)] public string Message;
    }
}
