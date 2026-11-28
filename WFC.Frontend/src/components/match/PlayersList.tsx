import { User } from 'lucide-react';
import { cn } from '@/lib/utils';

interface PlayersListProps {
  players: string[];
}

const PlayersList = ({ players }: PlayersListProps) => {
  if (players.length === 0) {
    return (
      <div className="text-center py-8 text-muted-foreground">
        <User className="w-12 h-12 mx-auto mb-3 opacity-30" />
        <p className="text-sm">No players have booked yet</p>
        <p className="text-xs mt-1">Be the first to join!</p>
      </div>
    );
  }

  return (
    <div className="space-y-2">
      {players.map((player, index) => (
        <div
          key={index}
          className={cn(
            "flex items-center gap-3 p-3 rounded-lg bg-muted/50",
            "opacity-0 animate-fade-in"
          )}
          style={{ animationDelay: `${index * 50}ms`, animationFillMode: 'forwards' }}
        >
          <div className="w-8 h-8 rounded-full bg-primary/10 flex items-center justify-center">
            <span className="text-sm font-semibold text-primary">
              {player.charAt(0).toUpperCase()}
            </span>
          </div>
          <span className="font-medium text-foreground">{player}</span>
          <span className="ml-auto text-xs text-muted-foreground">
            Player #{index + 1}
          </span>
        </div>
      ))}
    </div>
  );
};

export default PlayersList;
