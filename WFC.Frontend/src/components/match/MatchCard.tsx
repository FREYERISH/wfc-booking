import { Link } from 'react-router-dom';
import { Calendar, MapPin, Users, IndianRupee, Clock } from 'lucide-react';
import { Button } from '@/components/ui/button';
import { Badge } from '@/components/ui/badge';
import { Progress } from '@/components/ui/progress';
import { Match } from '@/types';
import { format } from 'date-fns';
import { cn } from '@/lib/utils';

interface MatchCardProps {
  match: Match;
  index?: number;
}

const MatchCard = ({ match, index = 0 }: MatchCardProps) => {
  const isFull = match.availableSlots === 0;
  const slotsPercentage = ((match.totalSlots - match.availableSlots) / match.totalSlots) * 100;
  
  // Dynamic color based on slot availability
  const getSlotStatus = () => {
    if (isFull) return 'full';
    if (slotsPercentage >= 80) return 'critical'; // Less than 20% slots left
    if (slotsPercentage >= 60) return 'warning'; // Less than 40% slots left
    if (slotsPercentage >= 40) return 'moderate'; // Less than 60% slots left
    return 'available'; // More than 60% slots left
  };

  const slotStatus = getSlotStatus();

  // Color configurations based on slot status
  const statusColors = {
    available: {
      bar: 'bg-success',
      text: 'text-success',
      badge: null,
      progressIndicator: 'bg-success',
      card: 'border-success/20',
    },
    moderate: {
      bar: 'bg-emerald-500',
      text: 'text-emerald-600',
      badge: null,
      progressIndicator: 'bg-emerald-500',
      card: 'border-emerald-500/20',
    },
    warning: {
      bar: 'bg-amber-500',
      text: 'text-amber-600',
      badge: { label: 'FILLING UP', className: 'bg-amber-500 text-white' },
      progressIndicator: 'bg-amber-500',
      card: 'border-amber-500/30',
    },
    critical: {
      bar: 'bg-orange-500',
      text: 'text-orange-600',
      badge: { label: 'ALMOST FULL', className: 'bg-orange-500 text-white' },
      progressIndicator: 'bg-orange-500',
      card: 'border-orange-500/40',
    },
    full: {
      bar: 'bg-destructive',
      text: 'text-destructive',
      badge: { label: 'FULL', className: 'bg-destructive text-destructive-foreground' },
      progressIndicator: 'bg-destructive',
      card: 'border-destructive/50',
    },
  };

  const colors = statusColors[slotStatus];

  return (
    <div 
      className={cn(
        "glass-card overflow-hidden group hover-lift",
        "opacity-0 animate-slide-up",
        colors.card
      )}
      style={{ animationDelay: `${index * 100}ms`, animationFillMode: 'forwards' }}
    >
      {/* Top accent bar - dynamic color */}
      <div className={cn("h-1.5 w-full transition-colors duration-300", colors.bar)} />

      <div className="p-6 space-y-5">
        {/* Date & Status */}
        <div className="flex items-start justify-between">
          <div className="space-y-1">
            <div className={cn("flex items-center gap-2 font-semibold", colors.text)}>
              <Calendar className="w-4 h-4" />
              <span>{format(new Date(match.matchDate), 'EEE, MMM d, yyyy')}</span>
            </div>
            <div className="flex items-center gap-2 text-muted-foreground text-sm">
              <Clock className="w-4 h-4" />
              <span>{format(new Date(match.matchDate), 'h:mm a')}</span>
            </div>
          </div>
          
          {colors.badge && (
            <Badge className={cn("text-xs font-semibold", colors.badge.className)}>
              {colors.badge.label}
            </Badge>
          )}
        </div>

        {/* Location */}
        <div className="flex items-center gap-2 text-foreground">
          <MapPin className="w-5 h-5 text-muted-foreground" />
          <span className="font-medium">{match.location}</span>
        </div>

        {/* Slots Progress */}
        <div className="space-y-2">
          <div className="flex items-center justify-between text-sm">
            <div className="flex items-center gap-2">
              <Users className="w-4 h-4 text-muted-foreground" />
              <span className="text-muted-foreground">Available Slots</span>
            </div>
            <span className={cn("font-semibold", colors.text)}>
              {match.availableSlots} / {match.totalSlots}
            </span>
          </div>
          <Progress 
            value={slotsPercentage} 
            className="h-2"
            indicatorClassName={colors.progressIndicator}
          />
        </div>

        {/* Price */}
        <div className="flex items-center justify-between pt-2 border-t border-border">
          <div className="flex items-center gap-1">
            <IndianRupee className={cn("w-5 h-5", colors.text)} />
            <span className="text-2xl font-bold text-foreground">{match.pricePerSlot}</span>
            <span className="text-sm text-muted-foreground">/ player</span>
          </div>
          
          <Link to={`/match/${match.matchId}`}>
            <Button 
              variant={isFull ? "outline" : "default"}
              disabled={isFull}
              className="gap-2"
            >
              {isFull ? 'View Details' : 'Book Now'}
            </Button>
          </Link>
        </div>
      </div>
    </div>
  );
};

export default MatchCard;
