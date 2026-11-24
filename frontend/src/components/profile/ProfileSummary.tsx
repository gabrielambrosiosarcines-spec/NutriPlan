import type { ProfileDemo } from '../../types'

type ProfileSummaryProps = {
  profile: ProfileDemo
}

export function ProfileSummary({ profile }: ProfileSummaryProps) {
  return (
    <div className="mt-[17px] flex items-center gap-4">
      <img
        alt={`Avatar de ${profile.fullName}`}
        className="size-[88px] shrink-0 rounded-full object-cover"
        src={profile.avatar}
      />
      <div className="min-w-0">
        <h2 className="text-[20px] font-bold leading-[24px] text-nutriplan-heading">
          {profile.fullName}
        </h2>
        <p className="mt-[3px] text-[14px] leading-[18px] text-nutriplan-muted">
          {profile.description}
        </p>
      </div>
    </div>
  )
}
