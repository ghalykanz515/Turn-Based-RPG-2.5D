using UnityEngine;
using UnityEngine.Playables; // Wajib untuk Timeline
using Fungus;

using RPGTest.Architecture;
using RPGTest.Core.Services;

namespace RPGTest.Core.Systems
{
    public class CutsceneController : MonoBehaviour
    {
        [Header("Cutscene ID")]
        public string cutsceneID; 

        [Header("Intro Setting")]
        public bool playOnStart = false;

        [Header("Sequence Trigger Cutscene")]
        public GameObject nextCutsceneTrigger;

        [Header("Cutscene Ref")]
        public PlayableDirector director;
        public Flowchart flowchart;

        private void Start()
        {
            if (ServiceLocator.Current.TryGet(out WorldProgress progress))
            {
                if (progress.HasPlayedCutscene(cutsceneID))
                {
                    if (nextCutsceneTrigger != null) nextCutsceneTrigger.SetActive(true);
                    gameObject.SetActive(false);
                    return; 
                }
            }

            if (playOnStart)
            {
                TryPlayCutscene();
            }
        }

        private void OnEnable()
        {
            if (director != null) 
            {
                director.played += OnTimelinePlayed;
                director.stopped += OnTimelineStopped;
            }
        }

        private void OnDisable()
        {
            if (director != null) 
            {
                director.played -= OnTimelinePlayed;
                director.stopped -= OnTimelineStopped;
            }
        }

        private void OnTimelinePlayed(PlayableDirector d) 
        { 
            SetCutscenePlaying(true);
        }

        private void OnTimelineStopped(PlayableDirector d) 
        {
            SetCutscenePlaying(false);

            if (nextCutsceneTrigger != null) 
            {
                nextCutsceneTrigger.SetActive(true);
            }

            gameObject.SetActive(false);
        }

        public void TryPlayCutscene()
        {
            if (ServiceLocator.Current.TryGet(out WorldProgress progress))
            {
                if (!progress.HasPlayedCutscene(cutsceneID))
                {
                    progress.MarkCutscenePlayed(cutsceneID);

                    if (director != null)  
                    {
                        SetCutscenePlaying(true);
                        director.Play();
                    }
                }
            }
        }

        private static void SetCutscenePlaying(bool playing)
        {
            if (ServiceLocator.Current.TryGet(out GameplayState state))
            {
                state.SetCutscenePlaying(playing);
            }
        }

        public void PauseTimelineAndPlayDialog(string blockName)
        {
            if (director != null) 
            {
                director.Pause();
            }

            if (flowchart != null) 
            {
                flowchart.ExecuteBlock(blockName);
            }
        }

        public void ResumeTimeline()
        {
            if (director != null) 
            {
                director.Play();
            }
        }
    }
}