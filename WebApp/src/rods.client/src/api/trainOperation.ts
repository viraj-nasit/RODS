import type { MessageKey } from '../contexts/LanguageContext'
import type { OperationAttribute, trainOperationLookupNames } from './train'

export type OperationLookup = typeof trainOperationLookupNames[number]
export interface OperationFieldDefinition { field: OperationAttribute; label: MessageKey; speed?: boolean; indicator?: boolean; lookup?: OperationLookup | 'station' }
export const trainOperationFields: OperationFieldDefinition[] = [
  { field: 'Tso', label: 'train_operation_tso', speed: true },
  { field: 'EquipmentRestriction', label: 'train_operation_equipment_restriction', speed: true },
  { field: 'Pso', label: 'train_operation_pso', speed: true },
  { field: 'Dgs', label: 'train_operation_dgs', speed: true },
  { field: 'SignalInd', label: 'train_operation_signal', indicator: true },
  { field: 'MiscInd', label: 'train_operation_misc', indicator: true },
  { field: 'MainTrackAuthorizationId', label: 'train_operation_authority', lookup: 'mainTrackAuthorization' },
  { field: 'MovementControlTypeId', label: 'train_operation_movement', lookup: 'movementControlType' },
  { field: 'EventRecorderInd', label: 'train_operation_recorder_present', indicator: true },
  { field: 'RecorderWorkInd', label: 'train_operation_recorder_functioning', indicator: true },
  { field: 'RecorderDownloadedInd', label: 'train_operation_recorder_downloaded', indicator: true },
  { field: 'CommunicationRecordedInd', label: 'train_operation_communications', indicator: true },
  { field: 'WhistleSoundedInd', label: 'train_operation_whistle', indicator: true },
  { field: 'CrewOriginId', label: 'train_operation_crew_origin', lookup: 'station' },
  { field: 'CrewDestinationId', label: 'train_operation_crew_destination', lookup: 'station' },
]
