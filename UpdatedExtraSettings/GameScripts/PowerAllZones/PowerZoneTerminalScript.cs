using ChainedPuzzles;
using GameData;
using LevelGeneration;
using SNetwork;
using UnityEngine;
using UpdatedExtraSettings.Managers;
using UpdatedExtraSettings.Managers.PowerOnZones;
using UpdatedExtraSettings.PluginInfo;
using static UpdatedExtraSettings.ConfigFiles.Extras;

namespace UpdatedExtraSettings.GameScripts.PowerAllZones
{
    public class PowerZoneTerminalScript : MonoBehaviour
    {
        public PowerAllZonesTerminalConfig? configData;
        private PowerZoneManager? zoneManager;
        private LG_ComputerTerminal? connectedTerminal, verificationTerminal;
        public ChainedPuzzleInstance? PuzzleToStart, PuzzleToVerify;
        private string? verificationCode;
        private bool commandUsed, verificationCommandUsed; //Are these needed?

        public void Setup(PowerAllZonesTerminalConfig config, LG_ComputerTerminal terminal, PowerZoneManager manager) 
        {
            configData = config;
            connectedTerminal = terminal;
            zoneManager = manager;
            commandUsed = false;

            ChainedPuzzleDataBlock blockForStart = GameDataBlockBase<ChainedPuzzleDataBlock>.GetBlock(config.TerminalCommandInfo.ChainedPuzzleID != 0 ? config.TerminalCommandInfo.ChainedPuzzleID : 4);
            ChainedPuzzleDataBlock? blockForVerify = null;
            if (config.VerificationCommandInfo != null)
                blockForVerify = GameDataBlockBase<ChainedPuzzleDataBlock>.GetBlock(config.VerificationCommandInfo.ChainedPuzzleID != 0 ? config.VerificationCommandInfo.ChainedPuzzleID : 4);

            PuzzleToStart = ChainedPuzzleManager.CreatePuzzleInstance(blockForStart, terminal.SpawnNode.m_area, terminal.m_wardenObjectiveSecurityScanAlign.position, terminal.m_wardenObjectiveSecurityScanAlign);
            connectedTerminal.m_command.AddCommand(config.TerminalCommandInfo.TerminalCommandSlot, config.TerminalCommandInfo.TerminalCommand, config.TerminalCommandInfo.CommandDescription, TERM_CommandRule.OnlyOnce);
            switch (config.VerificationType)
            {
                case ConfigFiles.eVerificationType.None:
                    PuzzleToStart.OnPuzzleSolved += (Action)(() =>
                    {
                        zoneManager.OnEventSolve();
                    });
                    break;
                case ConfigFiles.eVerificationType.TerminalCommand:
                    ExtraManager.SyncGenerateRandomNumber(0, ExtraManager.GetMaxTerminalsInZone(config.VerificationTerminalPlacement));
                    int terminalIndex = config.VerificationTerminalPlacement.Random ? ExtraManager.SyncedNumber : config.VerificationTerminalPlacement.GenTermIndex;
                    verificationTerminal = ExtraManager.GetTerminalFromIndex(config.VerificationTerminalPlacement, terminalIndex);
                    PuzzleToStart.OnPuzzleSolved += (Action)(() =>
                    {
                        verificationTerminal.m_command.AddCommand(config.VerificationCommandInfo.TerminalCommandSlot, config.VerificationCommandInfo.TerminalCommand, config.VerificationCommandInfo.CommandDescription, TERM_CommandRule.OnlyOnce);
                        verificationTerminal.AddLine(TerminalLineType.Normal, "");
                        verificationTerminal.AddLine(TerminalLineType.Normal, $"<color=orange>VERIFICATION TERMINAL FOR {terminal.PublicName}</color>");
                        connectedTerminal.m_command.AddOutput(TerminalLineType.Normal, "");
                        connectedTerminal.m_command.AddOutput(TerminalLineType.Fail, $"FINISH VERIFICATION FROM {verificationTerminal.PublicName}");
                    });
                    if (blockForVerify != null) 
                    {
                        PuzzleToVerify = ChainedPuzzleManager.CreatePuzzleInstance(blockForVerify, verificationTerminal.SpawnNode.m_area, verificationTerminal.m_wardenObjectiveSecurityScanAlign.position, verificationTerminal.m_wardenObjectiveSecurityScanAlign);
                        PuzzleToVerify.OnPuzzleSolved += (Action)(() =>
                        {
                            zoneManager.OnEventSolve();
                        });
                    }
                    break;
                case ConfigFiles.eVerificationType.VerificationCode:
                    verificationCode = SerialGenerator.GetCodeWord();
                    ExtraManager.SyncGenerateRandomNumber(0, ExtraManager.GetMaxTerminalsInZone(config.VerificationTerminalPlacement));
                    int tIndex = config.VerificationTerminalPlacement.Random ? ExtraManager.SyncedNumber : config.VerificationTerminalPlacement.GenTermIndex;
                    verificationTerminal = ExtraManager.GetTerminalFromIndex(config.VerificationTerminalPlacement, tIndex);
                    connectedTerminal.m_command.AddCommand(config.VerificationCommandInfo.TerminalCommandSlot, config.VerificationCommandInfo.TerminalCommand, config.VerificationCommandInfo.CommandDescription, TERM_CommandRule.Normal);
                    if (blockForVerify != null)
                    {
                        PuzzleToVerify = ChainedPuzzleManager.CreatePuzzleInstance(blockForVerify, connectedTerminal.SpawnNode.m_area, connectedTerminal.m_wardenObjectiveSecurityScanAlign.position, connectedTerminal.m_wardenObjectiveSecurityScanAlign);
                        PuzzleToVerify.OnPuzzleSolved += (Action)(() =>
                        {
                            zoneManager.OnEventSolve();
                        });
                    }
                    PuzzleToStart.OnPuzzleSolved += (Action)(() =>
                    {
                        TerminalLogFileData data = new()
                        {
                            FileName = "VERIFICATION_" + connectedTerminal.m_serialNumber + ".LOG",
                            FileContent = new Localization.LocalizedText() { UntranslatedText = $"The verification code for {connectedTerminal.PublicName} is <color=orange>{verificationCode}</color>" }
                        };
                        verificationTerminal.AddLocalLog(data);
                        connectedTerminal.m_command.AddOutput(TerminalLineType.Fail, $"RETRIEVE THE VERIFICATION CODE FROM {verificationTerminal.PublicName}");
                    });
                    break;
            }
        }

        private void VerificationCheck()
        {
            if (!verificationTerminal || configData.VerificationType != ConfigFiles.eVerificationType.TerminalCommand)
                return;

            if (!verificationCommandUsed && verificationTerminal.CommandIsUsed(configData.VerificationCommandInfo.TerminalCommandSlot))
            {
                if (SNet.IsMaster)
                    PuzzleToVerify.AttemptInteract(eChainedPuzzleInteraction.Activate);
                verificationCommandUsed = true;
            }
        }

        private void Update() 
        {
            VerificationCheck();

            if (commandUsed || !connectedTerminal.CommandIsUsed(configData.TerminalCommandInfo.TerminalCommandSlot))
                return;

            connectedTerminal.m_command.AddOutput(TerminalLineType.Warning, "BIOMETRIC SCAN NEEDED", 2f);
            connectedTerminal.m_command.AddOutputEmptyLine();
            connectedTerminal.m_command.OnEndOfQueue = (Action)(() =>
            {
                if (SNet.IsMaster)
                    PuzzleToStart.AttemptInteract(eChainedPuzzleInteraction.Activate);
                PluginSetup.LogSource.LogDebug("Starting ChainedPuzzle");
            });
            commandUsed = true;
        }

        public void OnCheckpointStored() { }
        public void OnCheckpointReload() 
        {
            commandUsed = false;
        }

        public void VerifyCode(string param1)
        {
            if (param1 == verificationCode)
            {
                connectedTerminal.m_command.AddOutput(TerminalLineType.ProgressWait, "Processing code. Please wait", 2f);
                connectedTerminal.m_command.AddOutput(TerminalLineType.Normal, "Verification code accepted", 2f);
                if (PuzzleToVerify)
                {
                    connectedTerminal.m_command.AddOutput(TerminalLineType.ProgressWait, "Starting biometric scan", 2f);
                    connectedTerminal.m_command.AddOutputEmptyLine();
                    connectedTerminal.m_command.OnEndOfQueue += (Action)(() =>
                    {
                        if (SNet.IsMaster)
                            PuzzleToVerify.AttemptInteract(eChainedPuzzleInteraction.Activate);
                    });
                }
                else
                {
                    connectedTerminal.m_command.AddOutput(TerminalLineType.Normal, "Zone powered", 1f);
                    connectedTerminal.m_command.AddOutputEmptyLine();
                    connectedTerminal.m_command.OnEndOfQueue += (Action)(() =>
                    {
                        zoneManager.OnEventSolve();
                    });
                }
            }
            else 
            {
                connectedTerminal.m_command.AddOutput(TerminalLineType.ProgressWait, "Processing code. Please wait", 2f);
                connectedTerminal.m_command.AddOutputEmptyLine();
                connectedTerminal.m_command.AddOutput(TerminalLineType.Fail, "ERROR: INCORRECT CODE", 2f);
                connectedTerminal.m_command.AddOutput(TerminalLineType.Warning, "RETURNING TO ROOT", 2f);
                connectedTerminal.m_command.AddOutput(TerminalLineType.Warning, "RETURNING TO ROOT", 2f);
                connectedTerminal.m_command.AddOutput(TerminalLineType.Warning, "RETURNING TO ROOT", 2f);
                connectedTerminal.m_command.AddOutputEmptyLine();
            }
        }
    }
}
