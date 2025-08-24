// TypeScript interfaces for Machine Monitoring System
// Provides type safety for SignalR communication and API responses

// ============================================================================
// HEATING SYSTEM INTERFACES
// ============================================================================

export interface MachineHeatingDataResponse {
    machineId: string;
    machineSerialNumber: string;
    requestedBy: string;
    retrievedAt: string;
    currentStatus: HeatingSystemStatus;
    currentTemperatures: TemperatureReading[];
    heatingElements: HeatingElementStatus[];
    temperatureComparisons: TemperatureComparison[];
    historicalData: HistoricalHeatingData[];
    alerts: HeatingAlert[];
    success: boolean;
    errorMessage?: string;
}

export interface HeatingSystemStatus {
    status: string;
    isEnabled: boolean;
    powerConsumption: number;
    efficiency: number;
    lastMaintenanceDate?: string;
    nextMaintenanceDate?: string;
}

export interface TemperatureReading {
    sensorId: string;
    sensorName: string;
    temperature: number;
    unit: string;
    timestamp: string;
    quality: string;
    location: string;
}

export interface HeatingElementStatus {
    elementId: string;
    elementName: string;
    isActive: boolean;
    powerOutput: number;
    temperature: number;
    maxTemperature: number;
    currentDraw: number;
    status: string;
    lastUpdated: string;
}

export interface TemperatureComparison {
    zone: string;
    targetTemperature: number;
    actualTemperature: number;
    variance: number;
    variancePercentage: number;
    isWithinRange: boolean;
    acceptableVariance: number;
}

export interface HistoricalHeatingData {
    timestamp: string;
    temperatures: Record<string, number>;
    powerConsumption: number;
    efficiency: number;
}

export interface HeatingAlert {
    alertId: string;
    alertType: string;
    severity: 'Info' | 'Warning' | 'Error' | 'Critical';
    message: string;
    triggeredAt: string;
    isActive: boolean;
    relatedComponent?: string;
}

// ============================================================================
// RECIPE EXECUTION INTERFACES
// ============================================================================

export interface RecipeExecutionStatus {
    machineId: string;
    recipeId: string;
    recipeName: string;
    batchNumber: string;
    status: 'NotStarted' | 'Running' | 'Paused' | 'Completed' | 'Error' | 'Cancelled';
    startedAt?: string;
    estimatedCompletionAt?: string;
    actualCompletionAt?: string;
    currentStep: RecipeStepStatus;
    allSteps: RecipeStepStatus[];
    progressPercentage: number;
    operatorId: string;
    operatorName: string;
}

export interface RecipeStepStatus {
    stepNumber: number;
    stepName: string;
    description: string;
    status: 'Pending' | 'InProgress' | 'Completed' | 'Skipped' | 'Error';
    startedAt?: string;
    completedAt?: string;
    duration?: number;
    parameters: Record<string, any>;
    actualValues: Record<string, any>;
    notes?: string;
}

// ============================================================================
// MACHINE CONTROL INTERFACES
// ============================================================================

export interface MachineControlCommand {
    commandId: string;
    machineId: string;
    commandType: 'Start' | 'Stop' | 'Pause' | 'Resume' | 'Emergency' | 'Reset' | 'Maintenance';
    parameters: Record<string, any>;
    issuedBy: string;
    issuedAt: string;
    priority: 'Low' | 'Normal' | 'High' | 'Emergency';
    requiresConfirmation: boolean;
}

export interface MachineControlResponse {
    commandId: string;
    machineId: string;
    success: boolean;
    message: string;
    executedAt: string;
    responseData?: Record<string, any>;
    errorCode?: string;
}

export interface MachineStatus {
    machineId: string;
    serialNumber: string;
    name: string;
    status: 'Offline' | 'Starting' | 'Idle' | 'Producing' | 'Error' | 'UnderMaintenance';
    isConnected: boolean;
    lastCommunication: string;
    currentRecipe?: string;
    currentBatch?: string;
    operatingHours: number;
    batchesProduced: number;
    location: string;
    branchId: string;
    branchName: string;
}

// ============================================================================
// SIGNALR HUB INTERFACES
// ============================================================================

export interface SignalRConnection {
    connectionId: string;
    isConnected: boolean;
    lastActivity: string;
    subscribedMachines: string[];
    subscribedBranches: string[];
    alertSubscriptions: string[];
}

export interface HubMessage {
    timestamp: string;
    messageType: string;
    data: any;
}

// Hub method signatures for type safety
export interface MachineMonitoringHubMethods {
    // Client-to-server methods
    subscribeToMachine(machineId: string): Promise<void>;
    unsubscribeFromMachine(machineId: string): Promise<void>;
    subscribeToBranch(branchId: string): Promise<void>;
    unsubscribeFromBranch(branchId: string): Promise<void>;
    subscribeToHeatingAlerts(severity?: string): Promise<void>;
    requestMachineStatus(machineId: string): Promise<void>;
    ping(): Promise<void>;
}

export interface MachineMonitoringHubEvents {
    // Server-to-client events
    connected(data: { connectionId: string; connectedAt: string; message: string }): void;
    subscriptionConfirmed(data: { machineId: string; groupName: string; subscribedAt: string }): void;
    unsubscriptionConfirmed(data: { machineId: string; groupName: string; unsubscribedAt: string }): void;
    branchSubscriptionConfirmed(data: { branchId: string; groupName: string; subscribedAt: string }): void;
    branchUnsubscriptionConfirmed(data: { branchId: string; groupName: string; unsubscribedAt: string }): void;
    alertSubscriptionConfirmed(data: { severity: string; groupName: string; subscribedAt: string }): void;
    statusRequested(data: { machineId: string; requestedAt: string; message: string }): void;
    pong(data: { timestamp: string; connectionId: string }): void;
    
    // Real-time data events
    heatingDataUpdate(data: { machineId: string; timestamp: string; data: MachineHeatingDataResponse }): void;
    temperatureAlert(data: { machineId: string; timestamp: string; alert: HeatingAlert }): void;
    machineStatusUpdate(data: { machineId: string; status: string; timestamp: string; additionalData?: any }): void;
    recipeExecutionUpdate(data: { machineId: string; timestamp: string; recipeStatus: RecipeExecutionStatus }): void;
    broadcastAlert(data: { message: string; severity: string; timestamp: string }): void;
    
    // Error handling
    error(message: string): void;
}

// ============================================================================
// API RESPONSE INTERFACES
// ============================================================================

export interface ApiResponse<T = any> {
    success: boolean;
    data?: T;
    message?: string;
    errors?: string[];
    timestamp: string;
}

export interface PaginatedResponse<T> extends ApiResponse<T[]> {
    totalCount: number;
    pageNumber: number;
    pageSize: number;
    totalPages: number;
    hasNextPage: boolean;
    hasPreviousPage: boolean;
}

// ============================================================================
// CHART AND VISUALIZATION INTERFACES
// ============================================================================

export interface ChartDataPoint {
    timestamp: string;
    value: number;
    label?: string;
    color?: string;
}

export interface TemperatureChartData {
    sensorName: string;
    data: ChartDataPoint[];
    targetTemperature?: number;
    warningThreshold?: number;
    criticalThreshold?: number;
}

export interface PowerConsumptionChartData {
    timestamp: string;
    totalPower: number;
    heatingPower: number;
    auxiliaryPower: number;
    efficiency: number;
}

// ============================================================================
// FILTER AND QUERY INTERFACES
// ============================================================================

export interface MachineFilter {
    branchId?: string;
    status?: string[];
    isConnected?: boolean;
    hasActiveAlerts?: boolean;
    searchTerm?: string;
}

export interface AlertFilter {
    severity?: string[];
    alertType?: string[];
    isActive?: boolean;
    machineId?: string;
    dateFrom?: string;
    dateTo?: string;
}

export interface HistoricalDataQuery {
    machineId: string;
    startDate: string;
    endDate: string;
    interval: 'minute' | 'hour' | 'day';
    sensors?: string[];
    includeAlerts?: boolean;
}

// ============================================================================
// UTILITY TYPES
// ============================================================================

export type AlertSeverity = 'Info' | 'Warning' | 'Error' | 'Critical';
export type MachineStatusType = 'Offline' | 'Starting' | 'Idle' | 'Producing' | 'Error' | 'UnderMaintenance';
export type RecipeStatusType = 'NotStarted' | 'Running' | 'Paused' | 'Completed' | 'Error' | 'Cancelled';
export type CommandType = 'Start' | 'Stop' | 'Pause' | 'Resume' | 'Emergency' | 'Reset' | 'Maintenance';
export type Priority = 'Low' | 'Normal' | 'High' | 'Emergency';

// ============================================================================
// CONFIGURATION INTERFACES
// ============================================================================

export interface MonitoringConfiguration {
    refreshInterval: number; // milliseconds
    alertRefreshInterval: number; // milliseconds
    maxHistoricalDataPoints: number;
    temperatureUnit: 'C' | 'F' | 'K';
    autoReconnect: boolean;
    reconnectInterval: number; // milliseconds
    maxReconnectAttempts: number;
}

export interface DashboardSettings {
    theme: 'light' | 'dark' | 'auto';
    language: string;
    timezone: string;
    dateFormat: string;
    numberFormat: string;
    showNotifications: boolean;
    soundAlerts: boolean;
    autoRefresh: boolean;
}
