import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { Loader2, IndianRupee, Shield, Lock } from 'lucide-react';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Checkbox } from '@/components/ui/checkbox';
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from '@/components/ui/select';
import { Match, CreateBookingDTO } from '@/types';
import { cn } from '@/lib/utils';

const bookingSchema = z.object({
  playerName: z.string().min(2, 'Name must be at least 2 characters').max(100),
  mobileNumber: z.string().regex(/^[0-9]{10}$/, 'Please enter a valid 10-digit mobile number'),
  email: z.string().email('Please enter a valid email address').max(255),
  numberOfPlayers: z.number().min(1).max(5),
  termsAccepted: z.boolean().refine((val) => val === true, {
    message: 'You must accept the terms and conditions',
  }),
});

type BookingFormData = z.infer<typeof bookingSchema>;

interface BookingFormProps {
  match: Match;
  onSubmit: (data: CreateBookingDTO) => Promise<void>;
  isLoading?: boolean;
}

const BookingForm = ({ match, onSubmit, isLoading = false }: BookingFormProps) => {
  const [numberOfPlayers, setNumberOfPlayers] = useState(1);
  const [termsAccepted, setTermsAccepted] = useState(false);
  const maxPlayers = Math.min(5, match.availableSlots);

  const {
    register,
    handleSubmit,
    setValue,
    formState: { errors },
  } = useForm<BookingFormData>({
    resolver: zodResolver(bookingSchema),
    defaultValues: {
      numberOfPlayers: 1,
      termsAccepted: false,
    },
  });

  const totalAmount = numberOfPlayers * match.pricePerSlot;

  const handleFormSubmit = async (data: BookingFormData) => {
    await onSubmit({
      matchId: match.matchId,
      playerName: data.playerName.trim(),
      mobileNumber: data.mobileNumber,
      email: data.email.trim().toLowerCase(),
      numberOfPlayers: data.numberOfPlayers,
    });
  };

  return (
    <form onSubmit={handleSubmit(handleFormSubmit)} className="space-y-5">
      {/* Player Name */}
      <div className="space-y-2">
        <Label htmlFor="playerName">Player Name *</Label>
        <Input
          id="playerName"
          placeholder="Enter your full name"
          {...register('playerName')}
          className={cn(errors.playerName && 'border-destructive')}
        />
        {errors.playerName && (
          <p className="text-xs text-destructive">{errors.playerName.message}</p>
        )}
      </div>

      {/* Mobile Number */}
      <div className="space-y-2">
        <Label htmlFor="mobileNumber">Mobile Number *</Label>
        <Input
          id="mobileNumber"
          placeholder="10-digit mobile number"
          {...register('mobileNumber')}
          className={cn(errors.mobileNumber && 'border-destructive')}
        />
        {errors.mobileNumber && (
          <p className="text-xs text-destructive">{errors.mobileNumber.message}</p>
        )}
      </div>

      {/* Email */}
      <div className="space-y-2">
        <Label htmlFor="email">Email Address *</Label>
        <Input
          id="email"
          type="email"
          placeholder="your@email.com"
          {...register('email')}
          className={cn(errors.email && 'border-destructive')}
        />
        {errors.email && (
          <p className="text-xs text-destructive">{errors.email.message}</p>
        )}
      </div>

      {/* Number of Players */}
      <div className="space-y-2">
        <Label>Number of Players *</Label>
        <Select
          value={numberOfPlayers.toString()}
          onValueChange={(value) => {
            const num = parseInt(value);
            setNumberOfPlayers(num);
            setValue('numberOfPlayers', num);
          }}
        >
          <SelectTrigger>
            <SelectValue placeholder="Select players" />
          </SelectTrigger>
          <SelectContent>
            {Array.from({ length: maxPlayers }, (_, i) => i + 1).map((num) => (
              <SelectItem key={num} value={num.toString()}>
                {num} {num === 1 ? 'Player' : 'Players'}
              </SelectItem>
            ))}
          </SelectContent>
        </Select>
        {errors.numberOfPlayers && (
          <p className="text-xs text-destructive">{errors.numberOfPlayers.message}</p>
        )}
      </div>

      {/* Total Amount */}
      <div className="p-4 rounded-lg bg-primary/5 border border-primary/20">
        <div className="flex items-center justify-between">
          <span className="text-muted-foreground">Total Amount</span>
          <div className="flex items-center gap-1">
            <IndianRupee className="w-5 h-5 text-primary" />
            <span className="text-2xl font-bold text-primary">{totalAmount}</span>
          </div>
        </div>
        <p className="text-xs text-muted-foreground mt-1">
          {numberOfPlayers} × ₹{match.pricePerSlot} per player
        </p>
      </div>

      {/* Terms */}
      <div className="flex items-start gap-3">
        <Checkbox
          id="terms"
          checked={termsAccepted}
          onCheckedChange={(checked) => {
            const isChecked = checked === true;
            setTermsAccepted(isChecked);
            setValue('termsAccepted', isChecked);
          }}
        />
        <Label htmlFor="terms" className="text-sm text-muted-foreground leading-relaxed">
          I agree to the terms and conditions and understand that bookings are non-refundable
        </Label>
      </div>
      {errors.termsAccepted && (
        <p className="text-xs text-destructive">{errors.termsAccepted.message}</p>
      )}

      {/* Submit Button */}
      <Button
        type="submit"
        variant="hero"
        size="xl"
        className="w-full"
        disabled={isLoading || match.availableSlots === 0}
      >
        {isLoading ? (
          <>
            <Loader2 className="w-5 h-5 animate-spin" />
            Processing...
          </>
        ) : (
          <>
            Proceed to Payment
            <IndianRupee className="w-5 h-5" />
            {totalAmount}
          </>
        )}
      </Button>

      {/* Security Badges */}
      <div className="flex items-center justify-center gap-6 pt-4 border-t border-border">
        <div className="flex items-center gap-2 text-xs text-muted-foreground">
          <Shield className="w-4 h-4 text-primary" />
          <span>Secure Payment</span>
        </div>
        <div className="flex items-center gap-2 text-xs text-muted-foreground">
          <Lock className="w-4 h-4 text-primary" />
          <span>SSL Encrypted</span>
        </div>
      </div>
    </form>
  );
};

export default BookingForm;
