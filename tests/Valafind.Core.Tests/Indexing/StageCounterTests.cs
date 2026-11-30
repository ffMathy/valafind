using Valafind.Core.Indexing;
using Xunit;

namespace Valafind.Core.Tests.Indexing;

public sealed class StageCounterTests
{
    [Fact]
    public void Counts_files_and_the_ones_handed_to_the_cloud_per_stage()
    {
        var counter = new StageCounter();
        counter.Found(IndexOrder.Documents);
        counter.Found(IndexOrder.Documents);
        counter.Found(IndexOrder.Images);
        var local = counter.For(IndexOrder.Documents);
        var online = counter.For(IndexOrder.Documents);
        online.Cloud();
        online.Cloud();
        local.Done();

        var stages = counter.Snapshot();
        Assert.Equal((1L, 2L, 0L, 1L), (stages[0].Done, stages[0].Total, stages[0].CloudDone, stages[0].CloudTotal));
        Assert.Equal((0L, 1L), (stages[1].Done, stages[1].Total));

        online.Done();
        stages = counter.Snapshot();
        Assert.Equal((2L, 1L, 1L), (stages[0].Done, stages[0].CloudDone, stages[0].CloudTotal));
    }

    [Fact]
    public void A_finished_pass_is_done_at_its_stored_totals()
    {
        var counter = new StageCounter();
        counter.SetComplete(StageCounter.Parse(StageCounter.Format([12, 3, 0, 1]))!);
        Assert.Equal([(12L, 12L), (3L, 3L), (0L, 0L), (1L, 1L)], counter.Snapshot().Select(s => (s.Done, s.Total)));
        Assert.Null(StageCounter.Parse(null));
        Assert.Null(StageCounter.Parse("1,2,3"));
        Assert.Null(StageCounter.Parse("1,2,x,4"));
    }

    [Fact]
    public void Files_in_cloud_folders_count_as_cloud_files_from_the_start()
    {
        var counter = new StageCounter();
        counter.Found(IndexOrder.Documents, cloud: true);
        counter.Found(IndexOrder.Documents);
        var inCloud = counter.For(IndexOrder.Documents, cloud: true);
        inCloud.Cloud(); // online-only too: counted once
        inCloud.Done();

        var stage = counter.Snapshot()[0];
        Assert.Equal((1L, 2L, 1L, 1L), (stage.Done, stage.Total, stage.CloudDone, stage.CloudTotal));
    }

    [Fact]
    public void A_finished_pass_keeps_its_cloud_totals()
    {
        var stored = StageCounter.Format([12, 3, 0, 1], [4, 0, 0, 1]);
        Assert.Equal("12,3,0,1;4,0,0,1", stored);
        var counter = new StageCounter();
        counter.SetComplete(StageCounter.Parse(stored)!, StageCounter.ParseCloud(stored));
        Assert.Equal([(4L, 4L), (0L, 0L), (0L, 0L), (1L, 1L)], counter.Snapshot().Select(s => (s.CloudDone, s.CloudTotal)));
        Assert.Null(StageCounter.ParseCloud("12,3,0,1"));
        Assert.Equal([12L, 3, 0, 1], StageCounter.Parse("12,3,0,1"));
    }
}
