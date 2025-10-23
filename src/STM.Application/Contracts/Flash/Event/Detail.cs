using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Contracts.Flash.Event;

public sealed record FlashReserveRequest(string ReservationId, string ItemId, int Qty, int TtlSeconds);
public sealed record FlashCommitRequest(string ReservationId, string OrderId);
