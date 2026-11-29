export interface TwoFactorStatus {
  isEnabled: boolean;
  isRequired: boolean;
  recoveryCodesLeft: number;
}
